using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class ProductService
{
    public List<ProductModel> Products { get; } = new();
    private readonly StorageService _storageService;
    private bool _isLoaded;

    public ProductService(StorageService storageService)
    {
        _storageService = storageService;
    }

    public void Add(ProductModel product)
    {
       Products.Add(product);
    }

    public void Remove(ProductModel product)
    {
        Products.Remove(product);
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
        if (string.IsNullOrWhiteSpace(product.Category))
        {
            statusMsg += "Musisz wybrać kategorię.";
        }

        return statusMsg;
    }

    public async Task LoadAsync()
    {
        if (_isLoaded)
        {
            return;
        }

        List<ProductModel> loaded = await _storageService.LoadProductsAsync();
        Products.AddRange(loaded);
        _isLoaded = true;
    }

    public async Task SaveAsync()
    {
        await _storageService.SaveProductsAsync(Products);
    }
}
