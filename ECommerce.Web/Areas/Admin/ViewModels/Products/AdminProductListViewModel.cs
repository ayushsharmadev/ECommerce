namespace ECommerce.Web.Areas.Admin.ViewModels.Products;

public class AdminProductListViewModel
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public string? ImageUrl { get; set; }

    public string SKU { get; set; } = string.Empty;

    public bool IsFeatured { get; set; }
}