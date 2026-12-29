namespace ECommerce.Web.ViewModels.CheckOut;

public sealed class CheckoutStartResultViewModel
{
    public string Status { get; set; } = string.Empty;
    public long? OrderId { get; set; }
    public PaymentCheckoutViewModel? Checkout { get; set; }
    public string? ErrorKey { get; set; }
}