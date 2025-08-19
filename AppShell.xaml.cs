using ITC2Wedstrijd.Views;

namespace ITC2Wedstrijd
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            
            Routing.RegisterRoute(nameof(ToewijzenPage), typeof(ToewijzenPage));
            Routing.RegisterRoute(nameof(PloegPage), typeof(PloegPage));
            Routing.RegisterRoute(nameof(SpelerPage), typeof(SpelerPage));
            Routing.RegisterRoute(nameof(CategoriePage), typeof(CategoriePage));
            Routing.RegisterRoute(nameof(SportPage), typeof(SportPage));
            Routing.RegisterRoute(nameof(ClubPage), typeof(ClubPage));
            Routing.RegisterRoute(nameof(WedstrijdPage), typeof(WedstrijdPage));
            Routing.RegisterRoute(nameof(WedstrijdDetailPage), typeof(WedstrijdDetailPage));

            Routing.RegisterRoute(nameof(ClubsPloegenPage), typeof(ClubsPloegenPage));
            Routing.RegisterRoute(nameof(PloegenSpelersPage), typeof(PloegenSpelersPage));
            Routing.RegisterRoute(nameof(PloegStatsPage), typeof(PloegStatsPage));
            Routing.RegisterRoute(nameof(TeamsApiPage), typeof(TeamsApiPage));
            Routing.RegisterRoute(nameof(TrainerToewijzenPage), typeof(TrainerToewijzenPage));

        }


        private static Task Go(string route) => Shell.Current.GoToAsync(route);

        
        private async void Nav_Home(object? s, EventArgs e) => await Go(nameof(MainPage));
        private async void Nav_Categorie(object? s, EventArgs e) => await Go(nameof(CategoriePage));
        private async void Nav_Club(object? s, EventArgs e) => await Go(nameof(ClubPage));
        private async void Nav_Sport(object? s, EventArgs e) => await Go(nameof(SportPage));
        private async void Nav_Speler(object? s, EventArgs e) => await Go(nameof(SpelerPage));
        private async void Nav_Ploeg(object? s, EventArgs e) => await Go(nameof(PloegPage));
        private async void Nav_Wedstrijd(object? s, EventArgs e) => await Go(nameof(WedstrijdPage));

        
        private async void Nav_ClubsPloegen(object? s, EventArgs e) => await Go(nameof(ClubsPloegenPage));
        private async void Nav_PloegenSpelers(object? s, EventArgs e) => await Go(nameof(PloegenSpelersPage));
        private async void Nav_PloegStats(object? s, EventArgs e) => await Go(nameof(PloegStatsPage));
    }
}
