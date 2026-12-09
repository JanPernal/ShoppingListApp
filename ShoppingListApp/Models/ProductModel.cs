using System.Text.Json.Serialization;

namespace ShoppingListApp.Models;

public class ProductModel
{
    public string Name { get; set; } = "";
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = AppConstants.DefaultUnit;
    public string CategoryName { get; set; } = AppConstants.DefaultCategory;
    [JsonIgnore] public CategoryModel? Category { get; set; }
    public bool IsBought { get; set; } = false;
    public bool IsOptional { get; set; } = false;
    public string StoreName { get; set; } = AppConstants.AnyStore;
    [JsonIgnore] public StoreModel? Store { get; set; }
}
