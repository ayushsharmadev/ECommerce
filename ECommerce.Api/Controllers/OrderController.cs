using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(
        IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var userId = long.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var orders =
            await _orderService.GetOrdersAsync(
                userId);

        return Ok(orders);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetOrder(
        long id)
    {
        var userId = long.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var order =
            await _orderService.GetOrderByIdAsync(
                userId,
                id);

        if (order == null)
            return NotFound();

        return Ok(order);
    }

    [HttpGet("{id:long}/details")]
    public async Task<IActionResult>
    GetDetails(long id)
    {
        var userId = long.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var order =
            await _orderService
                .GetOrderDetailsAsync(
                    userId,
                    id);

        if (order == null)
            return NotFound();

        return Ok(order);
    }
}