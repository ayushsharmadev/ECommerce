using ECommerce.Web.ViewModels.Category;
using Microsoft.AspNetCore.Http;

namespace ECommerce.Web.ViewModels.Admin;

public class AdminEditProductViewModel
{
    public long Id { get; set; }

    public long CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public string SKU { get; set; } = string.Empty;

    public decimal DiscountPercentage { get; set; }

    public bool IsFeatured { get; set; }

    public string? ImageUrl { get; set; }

    public IFormFile? PrimaryImage { get; set; }

    public List<CategoryViewModel> Categories { get; set; } = [];
}