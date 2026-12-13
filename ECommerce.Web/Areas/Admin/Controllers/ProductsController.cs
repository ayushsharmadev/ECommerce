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
    private readonly IWebHostEnvironment webHost;

    public ProductsController(ApiService apiService, IWebHostEnvironment webHost    )
    {
        _apiService = apiService;
        this.webHost = webHost;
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
            var uploadsFolder =
                Path.Combine(
                    webHost.WebRootPath,
                    "uploads",
                    "products");

            Directory.CreateDirectory(
                uploadsFolder);

            var fileName =
                $"{Guid.NewGuid()}{Path.GetExtension(model.PrimaryImage.FileName)}";

            var filePath =
                Path.Combine(
                    uploadsFolder,
                    fileName);

            using var stream =
                new FileStream(
                    filePath,
                    FileMode.Create);

            await model.PrimaryImage.CopyToAsync(stream);

            model.ImageUrl =
                $"/uploads/products/{fileName}";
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
    public async Task<IActionResult> Edit(long id, AdminCreateProductViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories =
                await _apiService.GetCategoriesAsync();

            return View(model);
        }

        if (model.PrimaryImage != null)
        {
            var uploadsFolder =
                Path.Combine(
                    webHost.WebRootPath,
                    "uploads",
                    "products");

            Directory.CreateDirectory(
                uploadsFolder);

            var fileName =
                $"{Guid.NewGuid()}{Path.GetExtension(model.PrimaryImage.FileName)}";

            var filePath =
                Path.Combine(
                    uploadsFolder,
                    fileName);

            using var stream =
                new FileStream(
                    filePath,
                    FileMode.Create);

            await model.PrimaryImage.CopyToAsync(stream);

            model.ImageUrl =
                $"/uploads/products/{fileName}";
        }

        await _apiService.UpdateProductAsync(
            id,
            model);

        return RedirectToAction(nameof(Index));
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