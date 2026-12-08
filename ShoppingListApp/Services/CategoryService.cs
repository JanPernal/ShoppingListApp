using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class CategoryService
{
    private readonly StorageService _storageService;
    private readonly AppDataModel _data;

    public CategoryService(StorageService storageService, AppDataModel data)
    {
        _storageService = storageService;
        _data = data;
    }

    public void Add(CategoryModel category)
    {
        _data.Categories.Add(category);
    }

    public List<string> GetNames()
    {
        return _data.Categories.Select(c => c.Name).ToList();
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
        return _data.Categories.Any(c => c.Name.ToLower() == name.ToLower());
    }

    public async Task LoadAsync()
    {
        if (_data.IsCategoriesLoaded)
        {
            return;
        }

        List<CategoryModel> loaded = await _storageService.LoadCategoriesAsync();
        _data.Categories.AddRange(loaded);
        if (_data.Categories.Count == 0)
        {
            AddDefaultCategories();
        }
        _data.IsCategoriesLoaded = true;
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
        await _storageService.SaveCategoriesAsync(_data.Categories);
    }

    public CategoryModel GetOrCreate(string name)
    {
        CategoryModel? category = _data.Categories.FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
        if (category == null)
        {
            category = new CategoryModel { Name = name };
            Add(category);
        }
        return category;
    }
}
