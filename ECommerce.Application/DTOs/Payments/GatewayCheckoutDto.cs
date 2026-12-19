namespace ECommerce.Application.DTOs.Payments;

public sealed class GatewayCheckoutDto
{
    public long OrderId { get; set; }
    public string GatewayOrderId { get; set; } = string.Empty;
    public string KeyId { get; set; } = string.Empty;
    public long AmountMinor { get; set; }
    public string Currency { get; set; } = string.Empty;
}