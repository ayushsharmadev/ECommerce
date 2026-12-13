namespace ECommerce.Application.DTOs.Orders;

public class OrderDetailDto
{
    public long Id { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? StatusReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public List<OrderItemDetailDto> Items { get; set; }  = new();
}