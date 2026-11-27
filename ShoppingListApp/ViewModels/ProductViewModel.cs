using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;

namespace ShoppingListApp.ViewModels;

public partial class ProductViewModel : ObservableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public UnitOfMeasure Unit { get; set; }

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(DecrementCommand))]
    private decimal quantity;

    public string QuantityText { get; set; } = "";
    public bool IsBought { get; set; } = false;
    public bool IsOptional { get; set; } = false;
    public string Store { get; set; } = "";
    public Guid CategoryId { get; set; }

    [RelayCommand]
    private void Increment()
    {
        Quantity++;
    }

    [RelayCommand(CanExecute = nameof(CanDecrement))]
    private void Decrement()
    {
        Quantity--;
    }

    public Product ToModel()
    {
        return new Product
        {
            Id = Id,
            Name = Name,
            Unit = Unit,
            Quantity = Quantity,
            IsBought = IsBought,
            IsOptional = IsOptional,
            Store = Store,
            CategoryId = CategoryId
        };
    }

    public ProductViewModel FromModel(Product p)
    {
        return new ProductViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Unit = p.Unit,
            Quantity = p.Quantity,
            IsBought = p.IsBought,
            IsOptional = p.IsOptional,
            Store = p.Store,
            CategoryId = p.CategoryId
        };
    }

    private bool CanDecrement()
    {
        return Quantity > 0;
    }

    // private string GetQuantityText(decimal quantity)
    // {
    //     return string.Format("{0} {1}", quantity, QuantityText);
    // }
}