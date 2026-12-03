namespace NNShop.Models;

public class ShopOrderItem
{
    public int Id { get; set; }
    public int ShopOrderId { get; set; }
    public ShopOrder? ShopOrder { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public required string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
