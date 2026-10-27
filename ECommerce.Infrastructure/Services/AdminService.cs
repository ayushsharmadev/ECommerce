using ECommerce.Application.DTOs.Admin;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly ApplicationDbContext _context;

    public AdminService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        return new DashboardDto
        {
            TotalUsers =
                await _context.Users.CountAsync(),

            TotalProducts =
                await _context.Products.CountAsync(),

            TotalOrders =
                await _context.Orders.CountAsync(),

            TotalRevenue =
                await _context.Orders
                    .SumAsync(x =>
                        (decimal?)x.TotalAmount)
                    ?? 0
        };
    }
}