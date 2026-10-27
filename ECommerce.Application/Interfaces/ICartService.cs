using ECommerce.Application.DTOs.Cart;
using ECommerce.Application.DTOs.Orders;

namespace ECommerce.Application.Interfaces;

public interface ICartService
{
    Task<CartDto> GetCartAsync(long userId);

    Task AddItemAsync(
        long userId,
        AddCartItemDto dto);

    Task<OrderDto> CheckoutAsync(long userId);
}