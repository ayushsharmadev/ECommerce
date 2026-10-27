namespace ECommerce.Application.DTOs.Payments;

public class CreatePaymentDto
{
    public long OrderId { get; set; }

    public decimal Amount { get; set; }
}