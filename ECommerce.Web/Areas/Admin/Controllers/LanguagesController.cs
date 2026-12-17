using ECommerce.Web.Services;
using ECommerce.Web.ViewModels.Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class LanguagesController : Controller
{
    private readonly ApiService _apiService;
    private readonly LocalizationService _localizer;

    public LanguagesController(ApiService apiService, LocalizationService localizer)
    {
        _apiService = apiService;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(bool addLanguage = false)
    {
        var languages = await _apiService.GetAdminLanguagesAsync();

        var statuses = new Dictionary<long, LanguageTranslationStatusViewModel>();

        foreach (var language in languages)
        {
            if (language.IsDefault)
                continue;

            statuses[language.Id] =
                await _apiService.GetLanguageTranslationStatusAsync(language.Id);
        }

        ViewBag.TranslationStatuses = statuses;
        ViewBag.OpenAddLanguageModal = addLanguage;

        return View(languages);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return RedirectToAction(nameof(Index), new { addLanguage = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LanguageViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Name) ||
            string.IsNullOrWhiteSpace(model.CultureCode))
        {
            TempData["LanguageErrorKey"] = "InvalidLanguageDetails";

            return RedirectToAction(nameof(Index), new
            {
                addLanguage = true
            });
        }

        var error = await _apiService.CreateAdminLanguageAsync(model);

        if (error != null)
        {
            TempData["LanguageErrorKey"] = error;

            return RedirectToAction(nameof(Index), new
            {
                addLanguage = true
            });
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(long id, bool isActive)
        {
        var error = await _apiService.SetLanguageStatusAsync(id, isActive);

        if (error != null)
            TempData["LanguageErrorKey"] = error;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AutoTranslate(long id)
    {
        try
        {
            var result = await _apiService.ImportLanguageTranslationsAsync(id);

            if (result.Imported > 0)
            {
                TempData["LanguageImportSuccess"] = true;
                TempData["LanguageImportedCount"] = result.Imported;
                TempData["LanguageRemainingCount"] = result.Remaining;
            }

            if (result.ErrorKey != null)
                TempData["LanguageErrorKey"] = result.ErrorKey;
        }
        catch (HttpRequestException)
        {
            TempData["LanguageErrorKey"] = "TranslationProviderUnavailable";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AutoTranslateBatch(long id)
    {
        try
        {
            var result = await _apiService.ImportLanguageTranslationsAsync(id);

            return Json(new
            {
                success = string.IsNullOrWhiteSpace(result.ErrorKey),
                imported = result.Imported,
                remaining = result.Remaining,
                totalKeys = result.TotalKeys,
                errorKey = result.ErrorKey
            });
        }
        catch (HttpRequestException)
        {
            return Json(new
            {
                success = false,
                imported = 0,
                remaining = 0,
                totalKeys = 0,
                errorKey = "TranslationProviderUnavailable"
            });
        }
        catch (TaskCanceledException)
        {
            return Json(new
            {
                success = false,
                imported = 0,
                remaining = 0,
                totalKeys = 0,
                errorKey = "TranslationProviderUnavailable"
            });
        }
    }
}