using ITC2Wedstrijd.ViewModels;

namespace ITC2Wedstrijd.Views
{
    public partial class TeamsApiPage : ContentPage
    {
        private readonly TeamsApiViewModel _vm;

        public TeamsApiPage(TeamsApiViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            BindingContext = _vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            
            await _vm.LoadAsyncCommand.ExecuteAsync(null);
        }
    }
}
