using System.ComponentModel.DataAnnotations;

namespace NNShop.Models;

public class CheckoutViewModel
{
    [Required, StringLength(100)]
    [Display(Name = "Full name")]
    public string CustomerName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(300)]
    [Display(Name = "Delivery address")]
    public string DeliveryAddress { get; set; } = string.Empty;
}
