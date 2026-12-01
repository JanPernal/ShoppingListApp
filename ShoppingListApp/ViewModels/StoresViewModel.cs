using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public partial class StoresViewModel : ObservableObject
{
    private readonly StoreService _stores;

    public ObservableCollection<string> Stores { get; } = new();

    public StoresViewModel(StoreService stores)
    {
        _stores = stores;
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
            Stores.Add(newStore.Name);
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
        foreach (string storeName in _stores.GetNames())
        {
            Stores.Add(storeName);
        }
    }
}