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

        }
    }
}
