using ECommerce.Web.Models;
using ECommerce.Web.Models.Common;
using ECommerce.Web.Services;
using ECommerce.Web.ViewModels.Home;
using ECommerce.Web.ViewModels.Product;
using ECommerce.Web.ViewModels.Wishlist;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ECommerce.Web.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly ApiService _apiService;

    public HomeController(ApiService apiService) => _apiService = apiService;

    public async Task<IActionResult> Index()
    {
        var productsTask = _apiService.GetAsync<PagedResult<ProductViewModel>>("api/products");
        var categoriesTask = _apiService.GetCategoriesAsync();
        var wishlistTask = User.Identity?.IsAuthenticated == true
            ? _apiService.GetWishlistAsync()
            : Task.FromResult<List<WishlistItemViewModel>>([]);

        await Task.WhenAll(productsTask, categoriesTask, wishlistTask);

        var wishlistedIds = wishlistTask.Result?
            .Select(w => w.ProductId)
            .ToHashSet() ?? [];

        var featuredProducts = productsTask.Result?.Items
            .Where(x => x.IsFeatured)
            .Select(p =>
            {
                p.IsWishlisted = wishlistedIds.Contains(p.Id);
                return p;
            })
            .ToList() ?? [];

        var model = new HomeViewModel
        {
            FeaturedProducts = featuredProducts,
            FeaturedCategories = categoriesTask.Result.Take(6).ToList()
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
