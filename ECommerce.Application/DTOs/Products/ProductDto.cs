namespace ECommerce.Application.DTOs.Products;

public class ProductDto
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string? CategoryName { get; set; }

    public int StockQuantity { get; set; }

    public string? PrimaryImageUrl { get; set; }

    public bool IsFeatured { get; set; }

    public List<ProductImageDto> Images
    {
        get;
        set;
    } = [];


    public decimal DiscountPercentage { get; set; }
    public decimal OriginalPrice =>
      DiscountPercentage > 0
      ? Math.Round(
          Price /
          (1 - (DiscountPercentage / 100)), 2)
      : Price;
}
