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

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var model = await _apiService.GetOrdersAsync(page, pageSize);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _apiService.GetOrderByIdAsync(id);

        if (model == null)
            return NotFound();

        model.Payment = await _apiService.GetOrderPaymentStatusAsync(id);

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Receipt(int id)
    {
        var order = await _apiService.GetOrderByIdAsync(id);

        if (order == null)
            return NotFound();

        var payment = await _apiService.GetOrderPaymentStatusAsync(id);

        if (payment == null || !payment.IsPaid)
            return NotFound();

        order.Payment = payment;

        Response.Headers.CacheControl = "no-store";

        return View(order);
    }

}