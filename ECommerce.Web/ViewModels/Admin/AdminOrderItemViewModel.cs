namespace ECommerce.Web.ViewModels.Admin
{
    public class AdminOrderItemViewModel
    {
        public string ProductName { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
