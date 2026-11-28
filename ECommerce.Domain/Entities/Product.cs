using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class Product : BaseEntity
{
    public long CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;

    public Category Category { get; set; } = null!;

    public Inventory? Inventory { get; set; }

    public ICollection<ProductImage> ProductImages
    {
        get;
        set;
    } = new List<ProductImage>();

    public bool IsFeatured { get; set; }

    public string SKU { get; set; } = string.Empty;


    public decimal DiscountPercentage { get; set; }

    public ICollection<WishlistItem>
    WishlistItems
    {
        get;
        set;
    }
=
new List<WishlistItem>();

}