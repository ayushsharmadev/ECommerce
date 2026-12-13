using ECommerce.Web.Services;
using ECommerce.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class LocalizationController : Controller
{
    private readonly ApiService _apiService;

    public LocalizationController(ApiService apiService)
    {
        _apiService = apiService;      
    }
    public async Task<IActionResult> Index()
    {
        var model =
            await _apiService.GetTranslationsAsync();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> LanguageKeys()
    {
        var model =
            await _apiService.GetLanguageKeysAsync();

        return View(model);
    }

    [HttpGet]
    public IActionResult CreateKey()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateKey(
        CreateLanguageKeyViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _apiService.CreateLanguageKeyAsync(
            model);

        return RedirectToAction(nameof(Index));
    }


    [HttpGet]
    public IActionResult CreateTranslation()
    {
        return View();
    }

    [HttpGet]
    public IActionResult EditTranslation(long id)
    {
        return View();
    }
}