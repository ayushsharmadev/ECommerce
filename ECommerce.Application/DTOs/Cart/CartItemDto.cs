namespace ECommerce.Application.DTOs.Cart;

public class CartItemDto
{
    public long ProductId { get; set; }

    public string ProductName { get; set; }
        = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public string? ImageUrl { get; set; }

    public decimal TotalPrice =>
        UnitPrice * Quantity;
}
