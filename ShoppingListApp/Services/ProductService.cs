using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class ProductService
{
    private readonly StorageService _storageService;
    private readonly AppDataModel _data;

    public ProductService(StorageService storageService, AppDataModel data)
    {
        _storageService = storageService;
        _data = data;
    }

    public void Add(ProductModel product)
    {
       _data.Products.Add(product);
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

        List<ProductModel> loaded = await _storageService.LoadProductsAsync();
        _data.Products.AddRange(loaded);
        _data.IsProductsLoaded = true;
    }

    public async Task SaveAsync()
    {
        await _storageService.SaveProductsAsync(_data.Products);
    }
}
