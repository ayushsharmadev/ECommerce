namespace ECommerce.Web.ViewModels.Order;

public class OrderDetailsViewModel
{
    public int Id { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    public List<OrderItemViewModel> Items { get; set; } = [];
}
