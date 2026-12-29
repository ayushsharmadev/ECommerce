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

    public async Task<List<OrderDto>> GetOrdersAsync(long userId)
    {
        return await _context.Orders.AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new OrderDto
            {
                Id = x.Id,
                OrderDate = x.CreatedAtUtc,
                TotalAmount = x.TotalAmount,
                Status = x.Status,
                ProductName = x.OrderItems
                    .OrderBy(i => i.Id)
                    .Select(i => i.Product.Name)
                    .FirstOrDefault() ?? string.Empty,
                ImageUrl = x.OrderItems
                    .OrderBy(i => i.Id)
                    .SelectMany(i => i.Product.ProductImages)
                    .OrderBy(p => p.DisplayOrder)
                    .Select(p => p.ImageUrl)
                    .FirstOrDefault(),
                ItemCount = x.OrderItems.Count()
            })
            .ToListAsync();
    }

    public async Task<OrderDto?> GetOrderByIdAsync(
        long userId,
        long orderId)
    {
        return await _context.Orders.AsNoTracking()
            .Where(x =>
                x.Id == orderId &&
                x.UserId == userId)
         .Select(x => new OrderDto
         {
             Id = x.Id,

             OrderDate = x.CreatedAtUtc,

             TotalAmount = x.TotalAmount,

             Status = x.Status,

             ProductName =
        x.OrderItems
        .Select(i => i.Product.Name)
        .FirstOrDefault() ?? "",

             ImageUrl =
        x.OrderItems
        .SelectMany(i => i.Product.ProductImages)
        .OrderBy(p => p.DisplayOrder)
        .Select(p => p.ImageUrl)
        .FirstOrDefault(),

             ItemCount =
        x.OrderItems.Count
         })
            .FirstOrDefaultAsync();
    }

    public async Task<OrderDetailDto?> GetOrderDetailsAsync(long userId, long orderId)
    {
        return await _context.Orders.AsNoTracking()
            .Where(x => x.Id == orderId && x.UserId == userId)
            .Select(x => new OrderDetailDto
            {
                Id = x.Id,
                TotalAmount = x.TotalAmount,
                Status = x.Status,
                StatusReason = x.StatusReason,
                CreatedAtUtc = x.CreatedAtUtc,
                Items = x.OrderItems
                    .Select(i => new OrderItemDetailDto
                    {
                        ProductId = i.ProductId,
                        ProductName = i.Product.Name,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        ImageUrl = i.Product.ProductImages
                            .OrderBy(p => p.DisplayOrder)
                            .Select(p => p.ImageUrl)
                            .FirstOrDefault()
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

}