namespace ECommerce.Application.DTOs.Admin;

public class AdminOrderDto
{
    public long Id { get; set; }

    public string CustomerEmail { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public string Status { get; set; } = string.Empty;
}