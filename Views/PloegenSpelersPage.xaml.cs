using ITC2Wedstrijd.ViewModels;

namespace ITC2Wedstrijd.Views
{
    public partial class PloegenSpelersPage : ContentPage
    {
        public PloegenSpelersPage(PloegenSpelersViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}
