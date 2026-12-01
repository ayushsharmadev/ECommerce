using ECommerce.Web.Models;
using ECommerce.Web.Models.Common;
using ECommerce.Web.Services;
using ECommerce.Web.ViewModels.Home;
using ECommerce.Web.ViewModels.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ECommerce.Web.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly ApiService _apiService;

        public HomeController(
            ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var products =
                await _apiService.GetAsync<
                    PagedResult<ProductViewModel>>(
                        "api/products");

            var categories =
                await _apiService.GetCategoriesAsync();

            var model = new HomeViewModel
            {

                FeaturedProducts =
    products?.Items
        .Where(x => x.IsFeatured)
        .ToList() ?? [],

                FeaturedCategories =
                    categories.Take(6).ToList()
            };

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
