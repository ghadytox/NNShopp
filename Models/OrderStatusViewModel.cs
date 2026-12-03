using System.ComponentModel.DataAnnotations;

namespace NNShop.Models;

public class OrderStatusViewModel
{
    public int Id { get; set; }

    [Required]
    public string Status { get; set; } = string.Empty;

    public string OrderNumber { get; set; } = string.Empty;
}
