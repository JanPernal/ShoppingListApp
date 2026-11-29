namespace ShoppingListApp.Pages;

public partial class ProductsListPage : ContentPage
{
    public ProductsListPage(ProductService products)
    {
        InitializeComponent();
        ProductsList.ItemsSource = products.Products;
    }
}