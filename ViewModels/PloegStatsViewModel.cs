using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ITC2Wedstrijd.Data;
using ITC2Wedstrijd.Data.IRepository;
using ITC2Wedstrijd.Models;

namespace ITC2Wedstrijd.ViewModels;

public partial class PloegStatsViewModel : BaseViewModel
{
    private readonly IWedstrijdRepository _wedRepo;
    private readonly PloegRepository _ploegRepo;

    public ObservableCollection<Ploeg> Ploegen { get; } = new();

    [ObservableProperty] private Ploeg? geselecteerdePloeg;
    [ObservableProperty] private PloegStat? result;

    public PloegStatsViewModel(IWedstrijdRepository wedRepo, PloegRepository ploegRepo)
    {
        _wedRepo = wedRepo;
        _ploegRepo = ploegRepo;

        Title = "Ploegresultaten";
        LoadPloegen();
    }

    private void LoadPloegen()
    {
        Ploegen.Clear();
        foreach (var p in _ploegRepo.PloegOphalen())
            Ploegen.Add(p);

        
        GeselecteerdePloeg = Ploegen.FirstOrDefault();
        if (GeselecteerdePloeg != null)
            LoadResult(GeselecteerdePloeg.Id);
    }

    partial void OnGeselecteerdePloegChanged(Ploeg? value)
    {
        if (value != null)
            LoadResult(value.Id);
        else
            Result = null;
    }

    private void LoadResult(int ploegId)
    {
        Result = _wedRepo.GetPloegResult(ploegId);
        if (Result != null)
            Title = Result.PloegNaam;
    }
}
