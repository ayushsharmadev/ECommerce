using ECommerce.Web.Services;
using ECommerce.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly ApiService _apiService;

    public CategoriesController(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        var model = await _apiService.GetAdminCategoriesAsync();
        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new AdminCategoryViewModel
        {
            IsActive = true
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminCategoryViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _apiService.CreateCategoryAsync(model);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var category =
            await _apiService
                .GetCategoryAsync(id);

        if (category == null)
            return RedirectToAction(nameof(Index));

        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
    long id,
    AdminCategoryViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _apiService
            .UpdateCategoryAsync(id, model);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        await _apiService.DeleteCategoryAsync(id);
        return RedirectToAction(nameof(Index));
    }
}