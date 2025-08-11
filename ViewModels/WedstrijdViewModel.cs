using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITC2Wedstrijd.Data.IRepository;
using ITC2Wedstrijd.Models;
using CommunityToolkit.Mvvm.Input;

namespace ITC2Wedstrijd.ViewModels;

public partial class WedstrijdViewModel : BaseViewModel
{
    private readonly IWedstrijdRepository _repo;

    [ObservableProperty]
    private ObservableCollection<WedstrijdListItem> wedstrijden = new();

    public WedstrijdViewModel(IWedstrijdRepository repo)
    {
        _repo = repo;
        Title = "Wedstrijden";
    }

    [RelayCommand]
    private void Load()
    {
        var list = _repo.GetAllForList();
        Wedstrijden = new ObservableCollection<WedstrijdListItem>(list);
    }



    [RelayCommand]
    private async Task NieuwAsync()
        => await Shell.Current.GoToAsync(nameof(WedstrijdDetailPage));

    [RelayCommand]
    private async Task OpenDetailAsync(WedstrijdListItem? item)
    {
        if (item is null) return;
        await Shell.Current.GoToAsync($"{nameof(WedstrijdDetailPage)}?id={item.Id}");
    }
}
