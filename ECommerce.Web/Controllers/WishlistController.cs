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
    public async Task<IActionResult> Toggle(long productId, bool isWishlisted)
    {
        if (productId <= 0)
            return BadRequest();

        if (isWishlisted)
            await _apiService.RemoveFromWishlistAsync(productId);
        else
            await _apiService.AddToWishlistAsync(productId);

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return Ok(new { isWishlisted = !isWishlisted });
        }

        return RedirectToAction(nameof(Index));
    }

}
