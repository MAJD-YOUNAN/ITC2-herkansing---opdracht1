using ITC2Wedstrijd.Views;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private string title;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        private bool isBusy;

        public bool IsNotBusy => !isBusy;

        [RelayCommand]
        public static async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
        [RelayCommand]
        public static async Task GoToClubAsync()
        {
            await Shell.Current.GoToAsync(nameof(ClubPage));
        }
        [RelayCommand]
        public static async Task GoToCategorieAsync()
        {
            await Shell.Current.GoToAsync(nameof(CategoriePage));
        }
        [RelayCommand]
        public static async Task GoToSportAsync()
        {
            await Shell.Current.GoToAsync(nameof(SportPage));
        }
        [RelayCommand]
        public static async Task GoToSpelerAsync()
        {
            await Shell.Current.GoToAsync(nameof(SpelerPage));
        }
        [RelayCommand]
        public static async Task GoToPloegAsync()
        {
            await Shell.Current.GoToAsync(nameof(PloegPage));
        }


        [RelayCommand]
        public static async Task GoToWedstrijdAsync()
        {
            await Shell.Current.GoToAsync(nameof(WedstrijdPage));
        }


        [RelayCommand]
        public static async Task GoToClubsPloegenAsync()
        {
            await Shell.Current.GoToAsync(nameof(ClubsPloegenPage));
        }

        [RelayCommand]
        public static async Task GoToPloegenSpelersAsync()
        {
            await Shell.Current.GoToAsync(nameof(PloegenSpelersPage));
        }



        
        [RelayCommand]
        public static async Task GoToPloegStatsAsync()
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(PloegStatsPage));
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Nav error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        public static async Task GoToTeamsApiAsync()
        {
            await Shell.Current.GoToAsync(nameof(TeamsApiPage));
        }


    }
}