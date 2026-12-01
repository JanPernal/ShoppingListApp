using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;

namespace ShoppingListApp.ViewModels;

public partial class ProductViewModel : ObservableObject
{
    private readonly ProductModel _product;

    public event Action<ProductViewModel>? Changed;
    public event Action<ProductViewModel>? BoughtChanged;

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string unit = string.Empty;
    [ObservableProperty] private string category = string.Empty;
    [ObservableProperty] private string store = string.Empty;
    [ObservableProperty] private bool isBought;

    [ObservableProperty][NotifyCanExecuteChangedFor(nameof(DecrementCommand))]
    private decimal quantity;

    public ProductViewModel(ProductModel product)
    {
        _product = product;
        Name = product.Name;
        Unit = product.Unit;
        Category = product.Category;
        Store =  product.Store;
        Quantity = product.Quantity;
        IsBought = product.IsBought;
    }

    public ProductModel GetModel()
    {
        return _product;
    }

    partial void OnQuantityChanged(decimal value)
    {
        _product.Quantity = value;
        Changed?.Invoke(this);
    }

    partial void OnIsBoughtChanged(bool value)
    {
        _product.IsBought = value;
        Changed?.Invoke(this);
        BoughtChanged?.Invoke(this);
    }

    [RelayCommand]
    private void Increment()
    {
        Quantity++;
    }

    [RelayCommand(CanExecute = nameof(CanDecrement))]
    private void Decrement()
    {
        Quantity--;
    }

    private bool CanDecrement()
    {
        return Quantity >= 1;
    }
}
