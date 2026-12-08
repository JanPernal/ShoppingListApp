using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public partial class ProductsListViewModel : ObservableObject
{
    private readonly ProductService _products;
    private readonly CategoryService _categories;
    private readonly AppDataModel _data;

    public ObservableCollection<CategoryViewModel> Categories { get; } = new();

    public ProductsListViewModel(ProductService products, CategoryService categories, AppDataModel data)
    {
        _products = products;
        _categories = categories;
        _data = data;
    }

    public async Task LoadAsync()
    {
        await _products.LoadAsync();
        await _categories.LoadAsync();
        Categories.Clear();
        AddCategories();
        AddProducts();
        RemoveEmptyCategories();
    }

    private void AddCategories()
    {
        foreach (string categoryName in _categories.GetNames())
        {
            Categories.Add(new CategoryViewModel(categoryName));
        }
    }

    private void AddProducts()
    {
        foreach (ProductModel model in _data.Products)
        {
            AddProduct(model);
        }
    }

    private void AddProduct(ProductModel model)
    {
        var product = new ProductViewModel(model);
        product.Changed += SaveProducts;
        GetCategory(product.Category).AddProduct(product);
    }

    private CategoryViewModel GetCategory(string name)
    {
        CategoryViewModel? category = Categories.FirstOrDefault(c => c.Name == name);
        if (category == null)
        {
            category = new CategoryViewModel(name);
            Categories.Add(category);
        }
        return category;
    }

    private void RemoveEmptyCategories()
    {
        foreach (CategoryViewModel category in Categories.ToList())
        {
            if (category.Products.Count == 0)
            {
                Categories.Remove(category);
            }
        }
    }

    private async void SaveProducts(ProductViewModel product)
    {
        await _products.SaveAsync();
    }

    [RelayCommand]
    private async Task Delete(ProductViewModel product)
    {
        _products.Remove(product.GetModel());
        GetCategory(product.Category).RemoveProduct(product);
        await _products.SaveAsync();
    }
}
