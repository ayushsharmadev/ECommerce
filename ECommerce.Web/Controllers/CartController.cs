using ECommerce.Web.Models.Requests;
using ECommerce.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ApiService _apiService;

    public CartController(ApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var cart = await _apiService.GetCartAsync();
        return View(cart);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        if (quantity < 1)
            quantity = 1;

        await _apiService.AddToCartAsync(
            new AddToCartRequest
            {
                ProductId = productId,
                Quantity = quantity
            });

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        await _apiService.UpdateCartAsync(
            new UpdateCartRequest
            {
                ProductId = productId,
                Quantity = quantity
            });

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int productId)
    {
        await _apiService.RemoveCartItemAsync(productId);
        return RedirectToAction(nameof(Index));
    }
}
