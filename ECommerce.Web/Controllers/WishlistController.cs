using ECommerce.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

[Authorize]
public class WishlistController
    : Controller
{
    private readonly ApiService _apiService;

    public WishlistController(
        ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult>
    Index()
    {
        var items =
            await _apiService
                .GetWishlistAsync();

        return View(items);
    }

    [HttpPost]
    public async Task<IActionResult>
    Add(long productId)
    {
        await _apiService
            .AddToWishlistAsync(
                productId);

        return Redirect(
            Request.Headers["Referer"]
            .ToString());
    }

    [HttpPost]
    public async Task<IActionResult>
    Remove(long productId)
    {
        await _apiService
            .RemoveFromWishlistAsync(
                productId);

        return RedirectToAction(
            nameof(Index));
    }
}