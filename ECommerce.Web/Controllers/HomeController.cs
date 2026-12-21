using ECommerce.Web.Models;
using ECommerce.Web.Models.Common;
using ECommerce.Web.Services;
using ECommerce.Web.ViewModels.Home;
using ECommerce.Web.ViewModels.Product;
using ECommerce.Web.ViewModels.Wishlist;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace ECommerce.Web.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly ApiService _apiService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ApiService apiService, ILogger<HomeController> logger)
    {
        _apiService = apiService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var products = await LoadOptionalAsync(
            () => _apiService.GetAsync<PagedResult<ProductViewModel>>("api/products"),
            "Products");

        var categories = await LoadOptionalAsync(
            () => _apiService.GetCategoriesAsync(),
            "Categories");

        var wishlist = User.Identity?.IsAuthenticated == true
            ? await LoadOptionalAsync(() => _apiService.GetWishlistAsync(), "Wishlist")
            : null;

        var wishlistedIds = wishlist?
            .Select(x => x.ProductId)
            .ToHashSet() ?? [];

        var featuredProducts = products?.Items?
            .Where(x => x.IsFeatured)
            .ToList() ?? [];

        foreach (var product in featuredProducts)
            product.IsWishlisted = wishlistedIds.Contains(product.Id);

        var model = new HomeViewModel
        {
            FeaturedProducts = featuredProducts,
            FeaturedCategories = categories?.Take(6).ToList() ?? []
        };

        ViewBag.HomeDataUnavailable = products == null || categories == null;

        return View(model);
    }

    private async Task<T?> LoadOptionalAsync<T>(Func<Task<T?>> loader, string source)
    {
        try
        {
            return await loader();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Home optional data unavailable: {Source}", source);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "Home optional data request timed out: {Source}", source);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Home optional data response invalid: {Source}", source);
        }

        return default;
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}