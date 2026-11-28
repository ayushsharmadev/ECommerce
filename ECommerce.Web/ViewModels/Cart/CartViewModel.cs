namespace ECommerce.Web.ViewModels.Cart;

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = [];

    public decimal GrandTotal =>
        Items.Sum(x => x.TotalPrice);

    public int TotalItems =>
        Items.Sum(x => x.Quantity);
}