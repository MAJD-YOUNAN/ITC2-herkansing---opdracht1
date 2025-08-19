using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITC2Wedstrijd.Models;
using ITC2Wedstrijd.Services.Interfaces;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class TeamsApiViewModel : BaseViewModel
    {
        private readonly ITheSportsDbService _svc;

        public ObservableCollection<TeamDto> Teams { get; } = new();

        [ObservableProperty]
        private string? errorText;

       
        public IAsyncRelayCommand LoadAsyncCommand { get; }

        public TeamsApiViewModel(ITheSportsDbService svc)
        {
            _svc = svc;
            Title = "Belgische teams (API)";

            
            LoadAsyncCommand = new AsyncRelayCommand(LoadAsync);
        }

        
        public async Task LoadAsync()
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
            catch (Exception ex)
            {
                ErrorText = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
