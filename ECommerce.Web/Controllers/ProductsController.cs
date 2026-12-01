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

        return View(response?.Items ?? []);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _apiService.GetProductByIdAsync(id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }
}