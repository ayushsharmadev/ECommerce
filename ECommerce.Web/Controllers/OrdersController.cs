using ECommerce.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly ApiService _apiService;

    public OrdersController(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        var orders =
            await _apiService.GetOrdersAsync();

        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order =
            await _apiService.GetOrderByIdAsync(id);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }
}