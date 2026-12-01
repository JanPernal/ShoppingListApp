namespace ShoppingListApp.Models;

public class ProductModel
{
    public string Name { get; set; } = "";
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "";
    public string Category { get; set; } = "Inne";
    public bool IsBought { get; set; }  = false;
    public bool IsOptional { get; set; } = false;
    public string Store { get; set; } = "Dowolny";
}
