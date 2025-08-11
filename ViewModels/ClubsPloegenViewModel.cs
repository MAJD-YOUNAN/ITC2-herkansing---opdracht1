using System.Collections.ObjectModel;
using ITC2Wedstrijd.Data;
using ITC2Wedstrijd.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class ClubsPloegenViewModel : BaseViewModel
    {
        private readonly ClubRepository _clubRepo;

        // Elke ClubGroep is zelf een collectie van ploeg-namen
        public ObservableCollection<ClubGroep> ClubsMetPloegen { get; } = new();

        public ClubsPloegenViewModel(ClubRepository clubRepo)
        {
            _clubRepo = clubRepo;
            Title = "Clubs & Ploegen";
            Load();
        }

        private void Load()
        {
            ClubsMetPloegen.Clear();

            var flatList = _clubRepo.GetClubsMetPloegen();

            foreach (var groep in flatList
                .GroupBy(c => new { c.ClubId, c.ClubNaam })
                .OrderBy(g => g.Key.ClubNaam))
            {
                var clubGroep = new ClubGroep(groep.Key.ClubNaam);

                foreach (var ploeg in groep.OrderBy(p => p.PloegNaam))
                {
                    if (!string.IsNullOrWhiteSpace(ploeg.PloegNaam))
                        clubGroep.Add(ploeg.PloegNaam!);
                }

                ClubsMetPloegen.Add(clubGroep);
            }
        }
    }

    public class ClubGroep : ObservableCollection<string>
    {
        public string ClubNaam { get; }
        public ClubGroep(string clubNaam) => ClubNaam = clubNaam;
    }
}
