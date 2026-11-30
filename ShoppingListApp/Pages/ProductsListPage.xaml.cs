using ShoppingListApp.ViewModels;

namespace ShoppingListApp.Pages;

public partial class ProductsListPage : ContentPage
{
    public ProductsListPage(ProductsListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}