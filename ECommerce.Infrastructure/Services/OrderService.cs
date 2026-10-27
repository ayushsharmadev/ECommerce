using ECommerce.Application.DTOs.Orders;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;

    public OrderService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<OrderDto>> GetOrdersAsync(
        long userId)
    {
        return await _context.Orders
            .Where(x => x.UserId == userId)
            .Select(x => new OrderDto
            {
                Id = x.Id,
                TotalAmount = x.TotalAmount,
                Status = x.Status
            })
            .ToListAsync();
    }

    public async Task<OrderDto?> GetOrderByIdAsync(
        long userId,
        long orderId)
    {
        return await _context.Orders
            .Where(x =>
                x.Id == orderId &&
                x.UserId == userId)
            .Select(x => new OrderDto
            {
                Id = x.Id,
                TotalAmount = x.TotalAmount,
                Status = x.Status
            })
            .FirstOrDefaultAsync();
    }

    public async Task<OrderDetailDto?> GetOrderDetailsAsync(
    long userId,
    long orderId)
    {
        return await _context.Orders
            .Where(x =>
                x.Id == orderId &&
                x.UserId == userId)
            .Select(x => new OrderDetailDto
            {
                Id = x.Id,
                TotalAmount = x.TotalAmount,
                Status = x.Status,
                Items = x.OrderItems
                    .Select(i => new OrderItemDetailDto
                    {
                        ProductName = i.Product.Name,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }
}