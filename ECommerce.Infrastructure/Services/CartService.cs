using ECommerce.Application.DTOs.Cart;
using ECommerce.Application.DTOs.Orders;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public class CartService : ICartService
{
    private readonly ApplicationDbContext _context;

    public CartService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddItemAsync(
        long userId,
        AddCartItemDto dto)
    {
        var cart = await _context.Carts
          .Include(x => x.CartItems)
    .ThenInclude(x => x.Product)
        .ThenInclude(x => x.ProductImages)
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (cart == null)
        {
            cart = new Cart
            {
                UserId = userId,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.Carts.Add(cart);

            await _context.SaveChangesAsync();
        }

        var existingItem = cart.CartItems
            .FirstOrDefault(x =>
                x.ProductId == dto.ProductId);

        if (existingItem != null)
        {
            existingItem.Quantity += dto.Quantity;
        }
        else
        {
            cart.CartItems.Add(new CartItem
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task<CartDto> GetCartAsync(long userId)
    {
        var cart = await _context.Carts
          .Include(x => x.CartItems)
    .ThenInclude(x => x.Product)
        .ThenInclude(x => x.ProductImages)
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (cart == null)
        {
            return new CartDto();
        }

        return new CartDto
        {
            Id = cart.Id,
            Items = cart.CartItems
.Select(x => new CartItemDto
{
    ProductId = x.ProductId,

    ProductName = x.Product.Name,

    UnitPrice = x.Product.Price,

    Quantity = x.Quantity,

    ImageUrl = x.Product.ProductImages
        .OrderBy(p => p.DisplayOrder)
        .Select(p => p.ImageUrl)
        .FirstOrDefault()
})
.ToList()
               ,

            TotalAmount = cart.CartItems
                .Sum(x => x.Product.Price * x.Quantity)
        };
    }

    public async Task<OrderDto> CheckoutAsync(long userId, long addressId)
    {
        using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var cart = await _context.Carts
              .Include(x => x.CartItems)
    .ThenInclude(x => x.Product)
        .ThenInclude(x => x.ProductImages)
                .FirstOrDefaultAsync(x =>
                    x.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                throw new Exception("Cart is empty.");
            }

            var totalAmount = cart.CartItems.Sum(x =>
                x.Quantity * x.Product.Price);

            // Inventory validation
            foreach (var item in cart.CartItems)
            {
                var inventory = await _context.Inventories
                    .FirstOrDefaultAsync(x =>
                        x.ProductId == item.ProductId);

                if (inventory == null)
                {
                    throw new Exception(
                        $"Inventory not found for Product {item.ProductId}");
                }

                if (inventory.QuantityAvailable < item.Quantity)
                {
                    throw new Exception(
                        $"Insufficient stock for Product {item.Product.Name}");
                }
            }

            var address =
    await _context.UserAddresses
        .FirstOrDefaultAsync(x =>
            x.Id == addressId &&
            x.UserId == userId);

            if (address == null)
            {
                throw new Exception(
                    "Invalid delivery address.");
            }

            var order = new Order
            {
                UserId = userId,

                ShippingAddressId =
          addressId,

                TotalAmount = totalAmount,

                Status =
          OrderStatus.Pending.ToString(),

                CreatedAtUtc =
          DateTime.UtcNow
            };
            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            foreach (var item in cart.CartItems)
            {
                var inventory = await _context.Inventories
                    .FirstAsync(x =>
                        x.ProductId == item.ProductId);

                // Reduce stock
                inventory.QuantityAvailable -= item.Quantity;

                _context.OrderItems.Add(
                    new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product.Price,
                        CreatedAtUtc = DateTime.UtcNow
                    });
            }

            // Empty cart
            _context.CartItems.RemoveRange(cart.CartItems);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return new OrderDto
            {
                Id = order.Id,
                TotalAmount = order.TotalAmount,
                Status = order.Status
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateCartItemAsync(
    long userId,
    int productId,
    int quantity)
    {
        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(x =>
                x.Cart.UserId == userId &&
                x.ProductId == productId);

        if (cartItem == null)
            throw new Exception("Cart item not found.");

        cartItem.Quantity = quantity;

        await _context.SaveChangesAsync();
    }

    public async Task RemoveCartItemAsync(
    long userId,
    int productId)
    {
        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(x =>
                x.Cart.UserId == userId &&
                x.ProductId == productId);

        if (cartItem == null)
            return;

        _context.CartItems.Remove(cartItem);

        await _context.SaveChangesAsync();
    }
}