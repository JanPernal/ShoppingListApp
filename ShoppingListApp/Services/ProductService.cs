using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class ProductService
{
    private readonly StorageService _storageService;
    private readonly AppDataModel _data;
    private readonly CategoryService _categories;
    private readonly StoreService _stores;

    public ProductService(StorageService storageService, AppDataModel data, CategoryService categories, StoreService stores)
    {
        _storageService = storageService;
        _data = data;
        _categories = categories;
        _stores = stores;
    }

    public void Add(ProductModel product)
    {
        Link(product);
        _data.Products.Add(product);
    }

    private void Link(ProductModel product)
    {
        product.Category = _categories.GetOrCreate(product.CategoryName);
        product.Store = _stores.GetOrCreate(product.StoreName);
    }

    public void Remove(ProductModel product)
    {
        _data.Products.Remove(product);
    }

    public bool CanAdd(ProductModel product)
    {
        return string.IsNullOrEmpty(GetStatusMessage(product));
    }

    public string GetStatusMessage(ProductModel product)
    {
        string statusMsg = "";
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            statusMsg += "Musisz ustawić nazwę produktu.\n";
        }
        if (product.Quantity <= 0)
        {
            statusMsg += "Ilość musi być większa niż 0.\n";
        }
        if (string.IsNullOrWhiteSpace(product.CategoryName))
        {
            statusMsg += "Musisz wybrać kategorię.";
        }

        return statusMsg;
    }

    public async Task LoadAsync()
    {
        if (_data.IsProductsLoaded)
        {
            return;
        }

        await _categories.LoadAsync();
        await _stores.LoadAsync();

        List<ProductModel> loaded = await _storageService.LoadProductsAsync();
        foreach (ProductModel product in loaded)
        {
            Add(product);
        }
        _data.IsProductsLoaded = true;
    }

    public async Task SaveAsync()
    {
        await _storageService.SaveProductsAsync(_data.Products);
    }
}
