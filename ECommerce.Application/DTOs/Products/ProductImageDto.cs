namespace ECommerce.Application.DTOs.Products;

public class ProductImageDto
{
    public long Id { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }
}