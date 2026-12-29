using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public sealed class InventoryReservation : BaseEntity
{
    public long OrderId { get; set; }
    public long ProductId { get; set; }
    public int Quantity { get; set; }
    public string Status { get; set; } = "Reserved";
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? ReleasedAtUtc { get; set; }
    public DateTime? ConsumedAtUtc { get; set; }
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}