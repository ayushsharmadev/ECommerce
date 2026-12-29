using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public sealed class RazorpayWebhookEvent : BaseEntity
{
    public string EventId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Status { get; set; } = "Received";
    public string? GatewayPaymentId { get; set; }
    public int AttemptCount { get; set; }
    public DateTime? ProcessingStartedAtUtc { get; set; }
    public DateTime? NextAttemptAtUtc { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }
    public string? LastErrorKey { get; set; }

    public Guid? ProcessingLeaseId { get; set; }
}