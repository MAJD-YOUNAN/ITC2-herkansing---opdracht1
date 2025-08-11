using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ITC2Wedstrijd.Data;
using ITC2Wedstrijd.Models;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class PloegenSpelersViewModel : BaseViewModel
    {
        private readonly SpelerPloegRepository _spelerPloegRepo;

        
        public ObservableCollection<PloegGroep> PloegenMetSpelers { get; } = new();

        public PloegenSpelersViewModel(SpelerPloegRepository spelerPloegRepo)
        {
            _spelerPloegRepo = spelerPloegRepo;
            Title = "Spelers per Ploeg";
            Load();
        }

        private void Load()
        {
            PloegenMetSpelers.Clear();

            var flat = _spelerPloegRepo.GetPloegenMetSpelers();

            foreach (var g in flat
                .GroupBy(x => new { x.PloegId, x.PloegNaam })
                .OrderBy(x => x.Key.PloegNaam))
            {
                var groep = new PloegGroep(g.Key.PloegNaam);

                foreach (var speler in g.OrderBy(x => x.SpelerNaam))
                {
                    if (!string.IsNullOrWhiteSpace(speler.SpelerNaam))
                        groep.Add(speler.SpelerNaam);
                }

                PloegenMetSpelers.Add(groep);
            }
        }
    }

    
    public class PloegGroep : ObservableCollection<string>
    {
        public string PloegNaam { get; }
        public PloegGroep(string ploegNaam) => PloegNaam = ploegNaam;
    }
}
