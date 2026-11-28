namespace ECommerce.Web.ViewModels.Product;

public class ProductViewModel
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

    public List<ProductImageViewModel> Images
    {
        get;
        set;
    } = [];

    public decimal? OriginalPrice { get; set; }

    public int DiscountPercentage =>
        OriginalPrice.HasValue &&
        OriginalPrice > Price
        ?
        (int)Math.Round(
            ((OriginalPrice.Value - Price)
            / OriginalPrice.Value) * 100)
        : 0;
}