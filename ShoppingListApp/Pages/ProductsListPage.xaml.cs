using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingListApp.Models;

namespace ShoppingListApp.Pages;

public partial class ProductsListPage : ContentPage
{
    public ProductsListPage(ProductService products)
    {
        InitializeComponent();
        ProductsList.ItemsSource = products.Products;
    }
}