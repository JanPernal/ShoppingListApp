using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ShoppingListApp.ViewModels;

public partial class CategoryViewModel : ObservableObject
{
    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private bool isExpanded = true;

    public ObservableCollection<ProductViewModel> Products { get; } = new();

    public CategoryViewModel(string name)
    {
        Name = name;
    }

    public void AddProduct(ProductViewModel product)
    {
        product.BoughtChanged += MoveProduct;
        Products.Add(product);
    }

    public void RemoveProduct(ProductViewModel product)
    {
        product.BoughtChanged -= MoveProduct;
        Products.Remove(product);
    }

    private void MoveProduct(ProductViewModel product)
    {
        int oldIndex = Products.IndexOf(product);
        if (product.IsBought)
        {
            Products.Move(oldIndex, Products.Count - 1);
        }
        else
        {
            Products.Move(oldIndex, 0);
        }
    }

    [RelayCommand]
    private void Toggle()
    {
        IsExpanded = !IsExpanded;
    }
}
