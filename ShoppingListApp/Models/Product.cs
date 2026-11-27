namespace ShoppingListApp.Models;

public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public UnitOfMeasure Unit { get; set; }
    public decimal Quantity { get; set; }
    public bool IsBought { get; set; } = false;
    public bool IsOptional { get; set; } = false;
    public string Store { get; set; } = "";
    public Guid CategoryId { get; set; }
}