using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public partial class StoresViewModel : ObservableObject
{
    private readonly StoreService _stores;
    private readonly AppDataModel _data;

    public ObservableCollection<StoreModel> Stores { get; } = new();

    public StoresViewModel(StoreService stores,  AppDataModel data)
    {
        _stores = stores;
        _data = data;
    }

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string statusMessage = string.Empty;

    [RelayCommand]
    private async Task Add()
    {
        var newStore = new StoreModel()
        {
            Name = Name,
        };

        StatusMessage = _stores.GetStatusMessage(newStore);

        if (_stores.CanAdd(newStore))
        {
            _stores.Add(newStore);
            Stores.Add(newStore);
            await _stores.SaveAsync();
            Clear();
        }
    }

    private void Clear()
    {
        Name = string.Empty;
        StatusMessage = string.Empty;
    }

    public async Task LoadAsync()
    {
        await _stores.LoadAsync();
        LoadStores();
    }

    private void LoadStores()
    {
        Stores.Clear();
        foreach (StoreModel store in _data.Stores)
        {
            Stores.Add(store);
        }
    }
}