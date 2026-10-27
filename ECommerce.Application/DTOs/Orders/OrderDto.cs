namespace ECommerce.Application.DTOs.Orders;

public class OrderDto
{
    public long Id { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;
}