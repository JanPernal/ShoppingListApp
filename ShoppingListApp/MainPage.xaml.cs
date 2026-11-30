using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp;

public partial class MainPage : ContentPage
{
    private readonly ProductService _products;
    public MainPage(ProductService products)
    {
        InitializeComponent();
        _products = products;
    }

    private void OnAddClicked(object? sender, EventArgs e)
    {
        string? unit = UnitPicker.SelectedItem as string;
        if (string.IsNullOrEmpty(unit)) unit = "szt";
        var newProduct = new ProductModel()
        {
            Name = NameEntry.Text,
            Quantity = decimal.TryParse(QuantityEntry.Text, out decimal quantity) ? quantity : 0,
            IsBought = false,
            Unit = unit
        };
        SetMessages(_products.GetStatusMessage(newProduct));
        if (_products.CanAdd(newProduct))
        {
            _products.Add(newProduct);
            ClearForm();
        }
    }

    private void SetMessages(string msg)
    {
        StatusLabel.Text = msg;
    }

    private void ClearForm()
    {
        NameEntry.Text = "";
        QuantityEntry.Text = "";
        UnitPicker.SelectedIndex = 0;
        StatusLabel.Text = "";
    }

}