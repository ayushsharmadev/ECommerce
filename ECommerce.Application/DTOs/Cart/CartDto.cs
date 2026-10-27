namespace ECommerce.Application.DTOs.Cart;

public class CartDto
{
    public long Id { get; set; }

    public List<CartItemDto> Items { get; set; } = [];

    public decimal TotalAmount { get; set; }
}