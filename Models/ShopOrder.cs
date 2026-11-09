namespace NNShop.Models;

public class ShopOrder
{
    public int Id { get; set; }
    public required string OrderNumber { get; set; }
    public required string CustomerName { get; set; }
    public required string Email { get; set; }
    public required string DeliveryAddress { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public required string Status { get; set; }
    public decimal Total { get; set; }
    public List<ShopOrderItem> Items { get; set; } = [];
}
