using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITC2Wedstrijd.Models;
using ITC2Wedstrijd.Data.IRepository;

namespace ITC2Wedstrijd.ViewModels
{
    [QueryProperty(nameof(Ploeg), nameof(Ploeg))]
    public partial class TrainerToewijzenViewModel : BaseViewModel
    {
        private readonly ITrainerRepository _trainerRepo;

        public TrainerToewijzenViewModel(ITrainerRepository trainerRepo)
        {
            _trainerRepo = trainerRepo;
            Title = "Trainers toewijzen";
        }

        [ObservableProperty] private Ploeg? ploeg;
        [ObservableProperty] private Trainer? geselecteerdeBeschikbare;
        [ObservableProperty] private Trainer? geselecteerdeInPloeg;

        public ObservableCollection<Trainer> Beschikbare { get; } = new();
        public ObservableCollection<Trainer> InPloeg { get; } = new();

        public async Task LoadAsync()
        {
            if (Ploeg is null) return;
            if (IsBusy) return;
            try
            {
                IsBusy = true;

                Beschikbare.Clear();
                InPloeg.Clear();

                foreach (var t in _trainerRepo.GetAvailableForPloeg(Ploeg.Id))
                    Beschikbare.Add(t);

                foreach (var t in _trainerRepo.GetByPloeg(Ploeg.Id))
                    InPloeg.Add(t);

                Title = $"Trainers toewijzen aan {Ploeg.Naam}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task ToevoegenAsync()
        {
            if (Ploeg == null || GeselecteerdeBeschikbare == null) return;
            _trainerRepo.AddToPloeg(Ploeg.Id, GeselecteerdeBeschikbare.Id);
            await LoadAsync();
        }

        [RelayCommand]
        private async Task VerwijderenAsync()
        {
            if (Ploeg == null || GeselecteerdeInPloeg == null) return;
            _trainerRepo.RemoveFromPloeg(Ploeg.Id, GeselecteerdeInPloeg.Id);
            await LoadAsync();
        }
    }
}
