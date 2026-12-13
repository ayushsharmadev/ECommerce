using ECommerce.Web.Services;
using ECommerce.Web.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApiService _apiService;

    public DashboardController(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        var dto = await _apiService.GetAdminDashboardAsync();

        var model = new AdminDashboardViewModel
        {
            TotalProducts = dto.TotalProducts,
            TotalCategories = dto.TotalCategories,
            TotalUsers = dto.TotalUsers,
            TotalOrders = dto.TotalOrders,
            TotalRevenue = dto.TotalRevenue,
            FeaturedProducts = dto.FeaturedProducts,
            LowStockProducts = dto.LowStockProducts,
            ActiveUsers = dto.ActiveUsers,
            RecentOrders = dto.RecentOrders.Select(x => new RecentOrderViewModel
            {
                Id = x.Id,
                CustomerEmail = x.CustomerEmail,
                TotalAmount = x.TotalAmount,
                CreatedAtUtc = x.CreatedAtUtc
            }).ToList() };

        return View(model);
    }
}