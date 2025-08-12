using ITC2Wedstrijd.Views;

namespace ITC2Wedstrijd.Views;

public partial class PloegPage : ContentPage
{
    public PloegPage(ITC2Wedstrijd.ViewModels.PloegViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    
    private async void Nav_Home(object sender, EventArgs e) => await Shell.Current.GoToAsync("//Home");
    private async void Nav_Categorie(object sender, EventArgs e) => await Shell.Current.GoToAsync("//Categorie");
    private async void Nav_Club(object sender, EventArgs e) => await Shell.Current.GoToAsync("//Club");
    private async void Nav_Sport(object sender, EventArgs e) => await Shell.Current.GoToAsync("//Sport");
    private async void Nav_Speler(object sender, EventArgs e) => await Shell.Current.GoToAsync("//Speler");
    private async void Nav_Ploeg(object sender, EventArgs e) => await Shell.Current.GoToAsync("//Ploeg");
    private async void Nav_Wedstrijd(object sender, EventArgs e) => await Shell.Current.GoToAsync("//Wedstrijden");

    
    private async void Nav_ClubsPloegen(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(ClubsPloegenPage));
    private async void Nav_PloegenSpelers(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(PloegenSpelersPage));
    private async void Nav_PloegStats(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(PloegStatsPage));
}
