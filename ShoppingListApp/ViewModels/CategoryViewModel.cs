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
        product.BoughtChanged += SortProducts;
        Products.Add(product);
        SortProducts(product);
    }

    public void RemoveProduct(ProductViewModel product)
    {
        product.BoughtChanged -= SortProducts;
        Products.Remove(product);
    }

    private void SortProducts(ProductViewModel product)
    {
        List<ProductViewModel> sorted = Products.OrderBy(p => p.GetSortOrder()).ToList();

        for (int newIndex = 0; newIndex < sorted.Count; newIndex++)
        {
            int oldIndex = Products.IndexOf(sorted[newIndex]);
            if (oldIndex != newIndex)
            {
                Products.Move(oldIndex, newIndex);
            }
        }
    }

    [RelayCommand]
    private void Toggle()
    {
        IsExpanded = !IsExpanded;
    }
}
