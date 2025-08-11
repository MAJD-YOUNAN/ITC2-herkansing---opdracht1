using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITC2Wedstrijd.Data.IRepository;
using ITC2Wedstrijd.Models;
using System.Collections.ObjectModel;

namespace ITC2Wedstrijd.ViewModels;

public partial class WedstrijdDetailViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IWedstrijdRepository _wedRepo;
    private readonly PloegRepository _ploegRepo;

    public WedstrijdDetailViewModel(IWedstrijdRepository wedRepo, PloegRepository ploegRepo)
    {
        _wedRepo = wedRepo;
        _ploegRepo = ploegRepo;

        Title = "Nieuwe Wedstrijd toevoegen";
        Datum = DateTime.Today;
        Ploegen = new ObservableCollection<Ploeg>();
    }

    public ObservableCollection<Ploeg> Ploegen { get; }

    [ObservableProperty] private Ploeg? geselecteerdeThuisPloeg;
    [ObservableProperty] private Ploeg? geselecteerdeUitPloeg;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNew))]
    private int id;

    public bool IsNew => Id == 0;

    [ObservableProperty] private DateTime datum;
    [ObservableProperty] private int thuisPloegScore;
    [ObservableProperty] private int uitPloegScore;

    [ObservableProperty] private string? errorText;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        LoadPloegen();

        if (query.TryGetValue("id", out var v) && int.TryParse(v?.ToString(), out var parsed) && parsed > 0)
        {
            LoadExisting(parsed);
        }
        else
        {
            Id = 0;
            Title = "Nieuwe Wedstrijd toevoegen";
            Datum = DateTime.Today;
            GeselecteerdeThuisPloeg = null;
            GeselecteerdeUitPloeg = null;
            ThuisPloegScore = 0;
            UitPloegScore = 0;
            ErrorText = null;
        }
    }

    private void LoadPloegen()
    {
        Ploegen.Clear();
        foreach (var p in _ploegRepo.PloegOphalen())
            Ploegen.Add(p);
    }

    private void LoadExisting(int id)
    {
        var w = _wedRepo.GetById(id);
        if (w is null) return;

        Id = w.Id;
        Title = "Wedstrijd bewerken";
        Datum = w.Datum;
        ThuisPloegScore = w.ThuisPloegScore;
        UitPloegScore = w.UitPloegScore;

        GeselecteerdeThuisPloeg = Ploegen.FirstOrDefault(x => x.Id == w.ThuisPloegId);
        GeselecteerdeUitPloeg = Ploegen.FirstOrDefault(x => x.Id == w.UitPloegId);
        ErrorText = null;
    }

    private bool Validate()
    {
        var fouten = new List<string>();

        if (GeselecteerdeThuisPloeg is null)
            fouten.Add("Ploeg 1 mag niet leeg zijn.");

        if (GeselecteerdeUitPloeg is null)
            fouten.Add("Ploeg 2 mag niet leeg zijn.");

        if (GeselecteerdeThuisPloeg != null && GeselecteerdeUitPloeg != null &&
            GeselecteerdeThuisPloeg.Id == GeselecteerdeUitPloeg.Id)
            fouten.Add("Ploeg 1 moet verschillend zijn van Ploeg 2.");

        ErrorText = fouten.Count > 0 ? string.Join("\n", fouten) : null;
        return fouten.Count == 0;
    }

    [RelayCommand]
    private async Task OpslaanAsync()
    {
        if (!Validate())
            return;

        try
        {
            var w = new Wedstrijd
            {
                Id = Id,
                Datum = Datum,
                ThuisPloegId = GeselecteerdeThuisPloeg!.Id,
                UitPloegId = GeselecteerdeUitPloeg!.Id,
                ThuisPloegScore = ThuisPloegScore,
                UitPloegScore = UitPloegScore
            };

            if (IsNew)
            {
                Id = _wedRepo.Insert(w);
                await Shell.Current.DisplayAlert("OK", "Wedstrijd toegevoegd.", "Top");
            }
            else
            {
                _wedRepo.Update(w);
                await Shell.Current.DisplayAlert("OK", "Wedstrijd gewijzigd.", "Top");
            }

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Fout", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task VerwijderenAsync()
    {
        if (IsNew)
        {
            await Shell.Current.DisplayAlert("Info", "Nog niet opgeslagen, niets te verwijderen.", "OK");
            return;
        }

        var ok = await Shell.Current.DisplayAlert("Bevestigen", "Wedstrijd verwijderen?", "Ja", "Nee");
        if (!ok) return;

        _wedRepo.Delete(Id);
        await Shell.Current.DisplayAlert("OK", "Wedstrijd verwijderd.", "OK");
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private void Deselecteren()
    {
        GeselecteerdeThuisPloeg = null;
        GeselecteerdeUitPloeg = null;
        ThuisPloegScore = 0;
        UitPloegScore = 0;
        ErrorText = null;
    }
}
