using ECommerce.Web.Services;
using ECommerce.Web.ViewModels.Localization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

public class AdminController : Controller
{
    private readonly ApiService _apiService;

    public AdminController(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Languages()
    {
        var model = await _apiService
            .GetLanguagesAsync();

        return View(model);
    }

    [HttpGet]
    public IActionResult CreateLanguage()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateLanguage(LanguageViewModel model)
    {
        await _apiService.CreateLanguageAsync(model);

        return RedirectToAction(nameof(Languages));
    }
}