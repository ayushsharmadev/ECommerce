namespace ECommerce.Web.Areas.Admin.ViewModels;

public class RecentOrderViewModel
{
    public long Id { get; set; }

    public string CustomerEmail { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}