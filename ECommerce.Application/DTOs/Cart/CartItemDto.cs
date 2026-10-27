namespace ECommerce.Application.DTOs.Cart;

public class CartItemDto
{
    public long ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Quantity { get; set; }
}