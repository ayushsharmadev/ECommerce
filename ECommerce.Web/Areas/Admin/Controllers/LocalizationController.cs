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
    private readonly LocalizationService _localizer;

    public LocalizationController(ApiService apiService, LocalizationService localizer)
    {
        _apiService = apiService;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 20, string? search = null, long? languageId = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 10, 50);
        search = search?.Trim();
        if (search?.Length > 100)
            search = search[..100];

        var model = await _apiService.GetTranslationsPageAsync(page, pageSize, search, languageId);
        model.Search = search;
        model.LanguageId = languageId;
        model.Languages = await _apiService.GetLanguagesAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> LanguageKeys()
    {
        return View(await _apiService.GetLanguageKeysAsync());
    }

    [HttpGet]
    public IActionResult CreateKey()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateKey(CreateLanguageKeyViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _apiService.CreateLanguageKeyAsync(model);
        return RedirectToAction(nameof(LanguageKeys));
    }

    private async Task PopulateOptionsAsync(TranslationEditorViewModel model)
    {
        model.Languages = (await _apiService.GetLanguagesAsync())
            .Where(x => x.IsActive).ToList();
        model.LanguageKeys = await _apiService.GetLanguageKeysAsync();
    }

    [HttpGet]
    public async Task<IActionResult> CreateTranslation()
    {
        var model = new TranslationEditorViewModel();
        await PopulateOptionsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTranslation(TranslationEditorViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateOptionsAsync(model);
            return View(model);
        }

        var error = await _apiService.SaveTranslationAsync(model);
        if (error != null)
        {
            ModelState.AddModelError(string.Empty, await _localizer.T(error));
            await PopulateOptionsAsync(model);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditTranslation(long id)
    {
        var model = await _apiService.GetTranslationForEditAsync(id);
        if (model == null)
            return NotFound();

        await PopulateOptionsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTranslation(long id, TranslationEditorViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await PopulateOptionsAsync(model);
            return View(model);
        }

        var error = await _apiService.SaveTranslationAsync(model);
        if (error != null)
        {
            ModelState.AddModelError(string.Empty, await _localizer.T(error));
            await PopulateOptionsAsync(model);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }
}