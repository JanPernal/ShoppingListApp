using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ProductService _products;
    public MainViewModel(ProductService products)
    {
        _products = products;
    }

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string quantityText = string.Empty;
    public decimal Quantity => decimal.TryParse(QuantityText, out decimal quantity) ? quantity : 0;
    [ObservableProperty] private string unit = "szt";
    [ObservableProperty] private string statusMessage = string.Empty;

    [RelayCommand]
    private async Task Add()
    {
        var newProduct = new ProductModel()
        {
            Name = Name,
            Quantity = Quantity,
            IsBought = false,
            Unit = Unit,
        };

        StatusMessage = _products.GetStatusMessage(newProduct);

        if (_products.CanAdd(newProduct))
        {
            _products.Add(newProduct);
            await _products.SaveAsync();
            Clear();
        }
    }

    private void Clear()
    {
        Name =  string.Empty;
        QuantityText = string.Empty;
        Unit = "szt";
        StatusMessage = string.Empty;
    }

    public async Task LoadAsync()
    {
        await _products.LoadAsync();
    }
}