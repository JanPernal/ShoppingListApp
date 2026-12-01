namespace ShoppingListApp.Models;

public class ProductModel
{
    public string Name { get; set; } = "";
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "";
    public bool IsBought { get; set; }  = false;
}
