namespace ECommerce.Application.DTOs.Orders;

public class OrderDetailDto
{
    public long Id { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    public List<OrderItemDetailDto> Items { get; set; }
        = new();
}