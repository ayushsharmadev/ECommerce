using ECommerce.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class UsersController : Controller
{
    private readonly ApiService _apiService;
    private readonly LocalizationService _localizer;

    public UsersController(ApiService apiService, LocalizationService localizer)
    {
        _apiService = apiService;
        _localizer = localizer;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _apiService.GetAdminUsersAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(long id)
    {
        var error = await _apiService.ToggleUserStatusAsync(id);

        if (error != null)
            TempData["Error"] = await _localizer.T(error);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MakeAdmin(long id)
    {
        var error = await _apiService.MakeAdminAsync(id);

        if (error != null)
            TempData["Error"] = await _localizer.T(error);

        return RedirectToAction(nameof(Index));
    }
}