namespace ECommerce.Application.Interfaces;

public interface IRazorpayGateway
{
    Task<string> CreateOrderAsync(long amountMinor, string currency, string receipt, CancellationToken ct = default);
    Task<GatewayPaymentInfo> GetPaymentAsync(string paymentId, CancellationToken ct = default);

    Task<GatewayOrderInfo?> GetOrderAsync(string gatewayOrderId, CancellationToken ct = default);
    Task<IReadOnlyList<GatewayPaymentInfo>> GetOrderPaymentsAsync(string gatewayOrderId, CancellationToken ct = default);
}

public sealed class GatewayPaymentInfo
{
    public string Id { get; set; } = string.Empty;
    public string OrderId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public long Amount { get; set; }
}

public sealed class GatewayOrderInfo
{
    public string Id { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public long Amount { get; set; }
    public long AmountPaid { get; set; }
}
