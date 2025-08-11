using ITC2Wedstrijd.ViewModels;

namespace ITC2Wedstrijd.Views
{
    public partial class ClubsPloegenPage : ContentPage
    {
        public ClubsPloegenPage(ClubsPloegenViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}
