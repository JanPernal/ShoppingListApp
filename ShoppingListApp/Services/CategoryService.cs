using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class CategoryService
{
    public List<CategoryModel> Categories { get; } = new();
    private readonly StorageService _storageService;
    private bool _isLoaded;

    public CategoryService(StorageService storageService)
    {
        _storageService = storageService;
    }

    public void Add(CategoryModel category)
    {
        Categories.Add(category);
    }

    public List<string> GetNames()
    {
        return Categories.Select(c => c.Name).ToList();
    }

    public bool CanAdd(CategoryModel category)
    {
        return string.IsNullOrEmpty(GetStatusMessage(category));
    }

    public string GetStatusMessage(CategoryModel category)
    {
        string statusMsg = "";
        if (string.IsNullOrWhiteSpace(category.Name))
        {
            statusMsg += "Musisz podać nazwę kategorii.";
        }
        if (Exists(category.Name))
        {
            statusMsg += "Taka kategoria już istnieje.";
        }

        return statusMsg;
    }

    private bool Exists(string name)
    {
        return Categories.Any(c => c.Name.ToLower() == name.ToLower());
    }

    public async Task LoadAsync()
    {
        if (_isLoaded)
        {
            return;
        }

        List<CategoryModel> loaded = await _storageService.LoadCategoriesAsync();
        Categories.AddRange(loaded);
        if (Categories.Count == 0)
        {
            AddDefaultCategories();
        }
        _isLoaded = true;
    }

    private void AddDefaultCategories()
    {
        string[] names = { "Nabiał", "Warzywa", "Owoce", "Pieczywo", "Mięso", "Napoje", "Chemia", "Inne" };
        foreach (string name in names)
        {
            Add(new CategoryModel { Name = name });
        }
    }

    public async Task SaveAsync()
    {
        await _storageService.SaveCategoriesAsync(Categories);
    }
}
