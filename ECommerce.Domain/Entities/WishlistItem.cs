using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class WishlistItem : BaseEntity
{
    public long UserId { get; set; }

    public User User { get; set; }
        = null!;

    public long ProductId { get; set; }

    public Product Product { get; set; }
        = null!;
}