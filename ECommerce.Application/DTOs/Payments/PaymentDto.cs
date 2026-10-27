namespace ECommerce.Application.DTOs.Payments;

public class PaymentDto
{
    public long Id { get; set; }

    public long OrderId { get; set; }

    public decimal Amount { get; set; }

    public string Status { get; set; } = string.Empty;
}