using System.ComponentModel.DataAnnotations;

namespace NNShop.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter a product name.")]
    [StringLength(100, ErrorMessage = "The product name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a product description.")]
    [StringLength(500, ErrorMessage = "The description cannot exceed 500 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Select a product category.")]
    [StringLength(50, ErrorMessage = "The category cannot exceed 50 characters.")]
    public string Category { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Enter a price greater than zero.")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Stock must be zero or greater.")]
    public int Stock { get; set; }
}
