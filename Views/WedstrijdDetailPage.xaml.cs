using ITC2Wedstrijd.ViewModels;

namespace ITC2Wedstrijd.Views;

public partial class WedstrijdDetailPage : ContentPage
{
    public WedstrijdDetailPage(WedstrijdDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
