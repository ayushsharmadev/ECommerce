namespace ECommerce.Application.DTOs.Admin;

public class AdminOrderDetailsDto
{
    public long Id { get; set; }

    public string CustomerEmail { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? StatusReason { get; set; }

    public DateTime OrderDate { get; set; }

    public List<AdminOrderItemDto> Items { get; set; } = [];

    public DateTime? ExpectedDeliveryDate { get; set; }

    public string? ShippingAddress { get; set; }
}