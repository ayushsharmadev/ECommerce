namespace ECommerce.Application.DTOs.Payments;

public sealed class CheckoutStartResultDto
{
    public string Status { get; set; } = string.Empty;
    public long? OrderId { get; set; }
    public PaymentCheckoutDto? Checkout { get; set; }
    public string? ErrorKey { get; set; }
}