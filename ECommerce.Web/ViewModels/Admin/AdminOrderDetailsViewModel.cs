using ECommerce.Web.ViewModels.Order;

namespace ECommerce.Web.ViewModels.Admin;

public class AdminOrderDetailsViewModel
{
    public long Id { get; set; }

    public string CustomerEmail { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? StatusReason { get; set; }

    public DateTime OrderDate { get; set; }

    public DateTime? ExpectedDeliveryDate { get; set; }

    public string? ShippingAddress { get; set; }

    public List<AdminOrderItemViewModel> Items { get; set; } = [];

    public OrderPaymentStatusViewModel? Payment { get; set; }
}