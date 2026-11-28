using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.Products;

public class CreateProductDto
{
    [Required]
    public long CategoryId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 99999999)]
    public decimal Price { get; set; }

    public bool IsFeatured { get; set; }

    public decimal DiscountPercentage { get; set; }

}