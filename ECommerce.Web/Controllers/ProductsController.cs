using ECommerce.Web.Models.Common;
using ECommerce.Web.Services;
using ECommerce.Web.ViewModels.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

[AllowAnonymous]
public class ProductsController : Controller
{
    private readonly ApiService _apiService;

    public ProductsController(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index(
        long? categoryId,
        string? search,
        decimal? minPrice,
        decimal? maxPrice,
        string? sortBy)
    {
        var endpoint =
            $"api/products?" +
            $"categoryId={categoryId}" +
            $"&search={search}" +
            $"&minPrice={minPrice}" +
            $"&maxPrice={maxPrice}" +
            $"&sortBy={sortBy}";

        var response =
            await _apiService.GetAsync<
                PagedResult<ProductViewModel>>(
                    endpoint);

        ViewBag.Search = search;
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.SortBy = sortBy;

        if (User.Identity?.IsAuthenticated == true)
        {
            var wishlist = await _apiService.GetWishlistAsync();

            var wishlistedIds = wishlist
                .Select(x => x.ProductId)
                .ToHashSet();

            foreach (var product in response?.Items ?? [])
            {
                product.IsWishlisted = wishlistedIds.Contains(product.Id);
            }
        }


        return View(response?.Items ?? []);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _apiService.GetProductByIdAsync(id);

        if (product == null)
        {
            return NotFound();
        }

        if (User.Identity?.IsAuthenticated == true)
        {
            var wishlist = await _apiService.GetWishlistAsync();

            product.IsWishlisted = wishlist.Any(x => x.ProductId == product.Id);
        }

        return View(product);
    }
}