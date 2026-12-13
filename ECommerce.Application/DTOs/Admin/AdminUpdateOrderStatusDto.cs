namespace ECommerce.Application.DTOs.Admin;

public class AdminUpdateOrderStatusDto
{
    public string Status { get; set; } = string.Empty;

    public string? Reason { get; set; }

    public DateTime? ExpectedDeliveryDate { get; set; }
}