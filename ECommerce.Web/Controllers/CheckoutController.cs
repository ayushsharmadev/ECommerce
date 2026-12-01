using ECommerce.Web.Services;
using ECommerce.Web.ViewModels.CheckOut;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly ApiService _apiService;

    public CheckoutController(ApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var addresses = await _apiService.GetAddressesAsync();
        var cart = await _apiService.GetCartAsync();

        var model = new CheckoutViewModel
        {
            Addresses = addresses,
            TotalAmount = cart?.GrandTotal ?? 0,
            SelectedAddressId = addresses
                .FirstOrDefault(x => x.IsDefault)?.Id ?? 0
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
    {
        if (model.SelectedAddressId <= 0)
        {
            ModelState.AddModelError(string.Empty, "Please select a delivery address.");
            model.Addresses = await _apiService.GetAddressesAsync();
            var cart = await _apiService.GetCartAsync();
            model.TotalAmount = cart?.GrandTotal ?? 0;
            return View("Index", model);
        }

        await _apiService.CheckoutAsync(model.SelectedAddressId);
        return RedirectToAction(nameof(Success));
    }

    [HttpGet]
    public IActionResult Success()
    {
        return View();
    }
}
