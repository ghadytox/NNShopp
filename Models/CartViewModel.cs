namespace NNShop.Models;

public class CartViewModel
{
    public List<CartLineViewModel> Items { get; init; } = [];
    public decimal Total { get; init; }
}
