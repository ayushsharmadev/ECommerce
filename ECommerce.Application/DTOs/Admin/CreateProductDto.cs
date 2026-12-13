namespace ECommerce.Application.DTOs.Admin;

public class CreateProductDto
{
    public long CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public string SKU { get; set; } = string.Empty;

    public decimal DiscountPercentage { get; set; }

    public bool IsFeatured { get; set; }

    public string? ImageUrl { get; set; }
}