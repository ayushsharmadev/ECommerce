using ECommerce.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly ApiService _apiService;

    public UsersController(ApiService apiService)
    {
        _apiService = apiService;
    }
    public async Task<IActionResult> Index()
    {
        var model = await _apiService.GetAdminUsersAsync();

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleStatus(
    long id)
    {
        await _apiService
            .ToggleUserStatusAsync(id);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> MakeAdmin(
    long id)
    {
        await _apiService
            .MakeAdminAsync(id);

        return RedirectToAction(nameof(Index));
    }

}