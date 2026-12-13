namespace ECommerce.Web.ViewModels.Admin;

public class AdminOrderViewModel
{
    public long Id { get; set; }

    public string CustomerEmail { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public string Status { get; set; } = string.Empty;
}