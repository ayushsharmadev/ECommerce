using ECommerce.Web.Services;
using ECommerce.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly ApiService _apiService;
    private readonly LocalizationService _langService;
    private readonly IWebHostEnvironment webHost;

    public ProductsController(ApiService apiService, IWebHostEnvironment webHost, LocalizationService langService)
    {
        _apiService = apiService;
        this.webHost = webHost;
        _langService = langService;
    }

    public async Task<IActionResult> Index()
    {
        var model = await _apiService.GetAdminProductsAsync();

        return View(model.Items);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new AdminCreateProductViewModel
        {
            Categories = await _apiService.GetCategoriesAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminCreateProductViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories =
                await _apiService.GetCategoriesAsync();

            return View(model);
        }

        if (model.PrimaryImage != null)
        {
            var allowedExtensions =
                new[] { ".jpg", ".jpeg", ".png", ".webp" };

            var extension =
                Path.GetExtension(model.PrimaryImage.FileName)
                    .ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(
                    string.Empty,
                    await _langService.T("InvalidImageFormat"));

                model.Categories =
                    await _apiService.GetCategoriesAsync();

                return View(model);
            }

            if (model.PrimaryImage.Length >
                5 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    string.Empty,
                    await _langService.T("ImageTooLarge"));

                model.Categories =
                    await _apiService.GetCategoriesAsync();

                return View(model);
            }
        }

        await _apiService.CreateProductAsync(model);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var product =
            await _apiService.GetProductForEditAsync(id);

        if (product == null)
            return RedirectToAction(nameof(Index));

        var model =
            new AdminEditProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                CategoryId = product.CategoryId,
                Price = product.Price,
                SKU = product.SKU,
                StockQuantity = product.StockQuantity,
                IsFeatured = product.IsFeatured,
                DiscountPercentage = product.DiscountPercentage,
                ImageUrl = product.ImageUrl,
                Categories = await _apiService.GetCategoriesAsync()
            };

        return View(model);
    }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, AdminEditProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories =
                    await _apiService.GetCategoriesAsync();

                return View(model);
            }

            if (model.PrimaryImage != null)
            {
                var allowedExtensions =
                    new[] { ".jpg", ".jpeg", ".png", ".webp" };

                var extension =
                    Path.GetExtension(model.PrimaryImage.FileName)
                        .ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        string.Empty,
                        await _langService.T("InvalidImageFormat"));

                    model.Categories =
                        await _apiService.GetCategoriesAsync();

                    return View(model);
                }

                if (model.PrimaryImage.Length >
                    5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        await _langService.T("ImageTooLarge"));

                    model.Categories =
                        await _apiService.GetCategoriesAsync();

                    return View(model);
                }
            }

        try
        {
            await _apiService.UpdateProductAsync(id, model);
            TempData["SuccessKey"] = "ProductUpdatedSuccessfully";
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException ex)
        {
            if (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                ModelState.AddModelError(string.Empty,
                    await _langService.T("ProductUpdateConflict"));
            }
            else
            {
                ModelState.AddModelError(string.Empty,
                    await _langService.T("ProductUpdateFailed"));
            }

            model.Categories = await _apiService.GetCategoriesAsync();
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        await _apiService
            .DeleteAdminProductAsync(id);

        return RedirectToAction(nameof(Index));
    }



}