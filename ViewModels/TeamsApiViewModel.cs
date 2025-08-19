using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using ITC2Wedstrijd.Models;
using ITC2Wedstrijd.Services.Interfaces;

namespace ITC2Wedstrijd.ViewModels;

public partial class TeamsApiViewModel : BaseViewModel
{
    private readonly ITheSportsDbService _svc;

    public ObservableCollection<TeamDto> Teams { get; } = new();

    [ObservableProperty] private string? errorText;
    [ObservableProperty] private string? zoekTerm;

    public IAsyncRelayCommand LoadAsyncCommand { get; }
    public IAsyncRelayCommand SearchAsyncCommand { get; }

    public TeamsApiViewModel(ITheSportsDbService svc)
    {
        _svc = svc;
        Title = "Belgische teams (API)";
        ZoekTerm = "";

        LoadAsyncCommand = new AsyncRelayCommand(LoadAsync);
        SearchAsyncCommand = new AsyncRelayCommand(SearchAsync);
    }

    private async Task LoadAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            ErrorText = null;
            Teams.Clear();

            var data = await _svc.GetTeamsAsync();
            var list = data?.teams ?? new List<TeamDto>();
            foreach (var t in list.OrderBy(t => t.strTeam))
                Teams.Add(t);
        }
        catch (Exception ex) { ErrorText = ex.Message; }
        finally { IsBusy = false; }
    }

    private async Task SearchAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            ErrorText = null;
            Teams.Clear();

            var q = (ZoekTerm ?? "").Trim();
            if (string.IsNullOrWhiteSpace(q))
            {
                await LoadAsync();
                return;
            }

            var data = await _svc.SearchTeamsAsync(q);
            var list = data?.teams ?? new List<TeamDto>();
            foreach (var t in list.OrderBy(t => t.strTeam))
                Teams.Add(t);

            if (Teams.Count == 0)
                ErrorText = $"Geen resultaten voor “{q}”.";
        }
        catch (Exception ex) { ErrorText = ex.Message; }
        finally { IsBusy = false; }
    }
}
