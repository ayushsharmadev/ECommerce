namespace ECommerce.Web.ViewModels.Order;

public class OrderViewModel
{
    public long Id { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public int ItemCount { get; set; }
}