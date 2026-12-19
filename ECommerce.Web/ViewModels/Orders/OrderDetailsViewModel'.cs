namespace ECommerce.Web.ViewModels.Order;

public class OrderDetailsViewModel
{
    public int Id { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? StatusReason { get; set; }

    public List<OrderItemViewModel> Items { get; set; } = [];

    public DateTime? StatusUpdatedAtUtc { get; set; }

    public DateTime? ExpectedDeliveryDate { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public OrderPaymentStatusViewModel? Payment { get; set; }
}
