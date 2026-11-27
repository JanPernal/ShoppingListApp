namespace ShoppingListApp.Models;

public class ShoppingList
{
    public Guid Id { get; set; } =  Guid.NewGuid();
    public string Name { get; set; } = "";
    public ListKind Kind { get; set; }
    public string Description { get; set; } = "";
    public List<Product> Products { get; set; } = [];
}