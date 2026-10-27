using ECommerce.Application.DTOs.Cart;
using ECommerce.Application.DTOs.Orders;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(
        AddCartItemDto dto)
    {
        var userId = long.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        await _cartService.AddItemAsync(
            userId,
            dto);

        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var userId = long.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var cart =
            await _cartService.GetCartAsync(userId);

        return Ok(cart);
    }

    [HttpPost("checkout")]
    public async Task<ActionResult<OrderDto>>
    Checkout()
    {
        var userId = long.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var order =
            await _cartService.CheckoutAsync(
                userId);

        return Ok(order);
    }
}