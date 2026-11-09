namespace NNShop.Models;

public class CartLineViewModel
{
    public required Product Product { get; init; }
    public int Quantity { get; init; }
    public decimal LineTotal => Product.Price * Quantity;
}
