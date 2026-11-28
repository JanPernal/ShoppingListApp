using ShoppingListApp.Models;

namespace ShoppingListApp;

public partial class MainPage : ContentPage
{
    private readonly ProductService _products;
    public MainPage(ProductService products)
    {
        InitializeComponent();
        _products = products;
    }

    public void OnAddClicked(object sender, EventArgs e)
    {
        string? Unit = UnitPicker.SelectedItem as string;
        if (string.IsNullOrEmpty(Unit)) Unit = "szt";
        _products.Add(
            new ProductModel()
            {
                Name = NameEntry.Text,
                Quantity = decimal.TryParse(QuantityEntry.Text, out decimal quantity) ? quantity : 1,
                IsBought = false,
                Unit = Unit
            });
    }

}