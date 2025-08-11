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
    }

    [RelayCommand]
    private async Task OpslaanAsync()
    {


        try
        {
            IsBusy = true;

            var w = new Wedstrijd
            {
                Id = Id,
                Datum = Datum,
                ThuisPloegId = GeselecteerdeThuisPloeg?.Id ?? 0,
                UitPloegId = GeselecteerdeUitPloeg?.Id ?? 0,
                ThuisPloegScore = ThuisPloegScore,
                UitPloegScore = UitPloegScore
            };

            if (Id == 0)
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
        finally
        {
            IsBusy = false;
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

        try
        {
            _wedRepo.Delete(Id);
            await Shell.Current.DisplayAlert("OK", "Wedstrijd verwijderd.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Fout", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private void Deselecteren()
    {
        GeselecteerdeThuisPloeg = null;
        GeselecteerdeUitPloeg = null;
        ThuisPloegScore = 0;
        UitPloegScore = 0;
    }
}
