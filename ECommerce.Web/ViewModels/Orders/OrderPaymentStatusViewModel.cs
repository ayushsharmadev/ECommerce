namespace ECommerce.Web.ViewModels.Order;

public sealed class OrderPaymentStatusViewModel
{
    public long OrderId { get; set; }
    public long? PaymentId { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public string? GatewayPaymentId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime? PaidAtUtc { get; set; }
    public bool IsPaid { get; set; }
}