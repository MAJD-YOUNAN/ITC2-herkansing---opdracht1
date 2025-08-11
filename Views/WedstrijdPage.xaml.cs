using ITC2Wedstrijd.ViewModels;

namespace ITC2Wedstrijd.Views;

public partial class WedstrijdPage : ContentPage
{
    private readonly WedstrijdViewModel _vm;

    public WedstrijdPage(WedstrijdViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadCommand.Execute(null);
    }

    private void Refresh_Clicked(object sender, EventArgs e)
    {
        _vm.LoadCommand.Execute(null);
    }
}
