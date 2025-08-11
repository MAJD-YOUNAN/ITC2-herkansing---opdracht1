using ITC2Wedstrijd.ViewModels;

namespace ITC2Wedstrijd.Views;

public partial class PloegStatsPage : ContentPage
{
    public PloegStatsPage(PloegStatsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
