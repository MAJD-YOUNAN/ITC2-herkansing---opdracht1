using ITC2Wedstrijd.ViewModels;

namespace ITC2Wedstrijd.Views
{
    public partial class TrainerToewijzenPage : ContentPage
    {
        private readonly TrainerToewijzenViewModel _vm;

        public TrainerToewijzenPage(TrainerToewijzenViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            BindingContext = _vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _vm.LoadAsync();
        }
    }
}
