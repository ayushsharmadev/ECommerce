using ECommerce.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

[Authorize]
public class WishlistController : Controller
{
    private readonly ApiService _apiService;

    public WishlistController(ApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _apiService.GetWishlistAsync();
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(long productId)
    {
        await _apiService.AddToWishlistAsync(productId);

        var referer = Request.Headers.Referer.ToString();
        if (!string.IsNullOrEmpty(referer) && Url.IsLocalUrl(referer))
        {
            return Redirect(referer);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(long productId)
    {
        await _apiService.RemoveFromWishlistAsync(productId);
        return RedirectToAction(nameof(Index));
    }
}
