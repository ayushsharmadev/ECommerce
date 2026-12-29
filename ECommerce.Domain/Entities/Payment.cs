using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class Payment : BaseEntity
{
    public long OrderId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string ProviderReference { get; set; } = string.Empty;
    public string? GatewayPaymentId { get; set; }
    public DateTime? VerifiedAtUtc { get; set; }
    public DateTime? RefundedAtUtc { get; set; }
    public Order Order { get; set; } = null!;
    public Guid? CheckoutAttemptId { get; set; }
}