namespace ECommerce.Application.DTOs.Admin;

public class RecentOrderDto
{
    public long Id { get; set; }

    public string CustomerEmail { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}