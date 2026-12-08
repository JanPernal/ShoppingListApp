using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public partial class CategoriesViewModel : ObservableObject
{
    private readonly CategoryService _categories;
    private readonly AppDataModel _data;

    public ObservableCollection<CategoryModel> Categories { get; } = new();

    public CategoriesViewModel(CategoryService categories,  AppDataModel data)
    {
        _categories = categories;
        _data = data;
    }

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string statusMessage = string.Empty;

    [RelayCommand]
    private async Task Add()
    {
        var newCategory = new CategoryModel()
        {
            Name = Name,
        };

        StatusMessage = _categories.GetStatusMessage(newCategory);

        if (_categories.CanAdd(newCategory))
        {
            _categories.Add(newCategory);
            Categories.Add(newCategory);
            await _categories.SaveAsync();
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
        await _categories.LoadAsync();
        LoadCategories();
    }

    private void LoadCategories()
    {
        Categories.Clear();
        foreach (CategoryModel category in _data.Categories)
        {
            Categories.Add(category);
        }
    }
}
