using ECommerce.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OrdersController : Controller
{

    private readonly ApiService _apiService;    

    public OrdersController(ApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var model = await _apiService.GetAdminOrdersAsync(page, pageSize);
        return View(model);
    }


    [HttpPost]
    public async Task<IActionResult> UpdateStatus(long id, string status, string? reason, DateTime? expectedDeliveryDate)
    {
        await _apiService.UpdateOrderStatusAsync(id, status, reason, expectedDeliveryDate);
        return RedirectToAction(nameof(Details), new { id });
    }


    [HttpGet]
    public async Task<IActionResult>Details(long id)
    {
        var model = await _apiService.GetAdminOrderDetailsAsync(id);

        if (model == null)
            return RedirectToAction(nameof(Index));

        return View(model);
    }
}