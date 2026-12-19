using ECommerce.Web.Services;
using ECommerce.Web.ViewModels.CheckOut;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly ApiService _apiService;
    private readonly LocalizationService _localizer;

    public CheckoutController(ApiService apiService, LocalizationService localizer)
    {
        _apiService = apiService;
        _localizer = localizer;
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
            SelectedAddressId = addresses.FirstOrDefault(x => x.IsDefault)?.Id ?? 0
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
    {
        if (model.SelectedAddressId <= 0)
        {
            ModelState.AddModelError(string.Empty, await _localizer.T("SelectDeliveryAddress"));
            model.Addresses = await _apiService.GetAddressesAsync();
            model.TotalAmount = (await _apiService.GetCartAsync())?.GrandTotal ?? 0;
            return View("Index", model);
        }

        try
        {
            var payment = await _apiService.StartGatewayPaymentAsync(model.SelectedAddressId);
            return View("Pay", payment);
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, await _localizer.T("PaymentInitializationFailed"));
            model.Addresses = await _apiService.GetAddressesAsync();
            model.TotalAmount = (await _apiService.GetCartAsync())?.GrandTotal ?? 0;
            return View("Index", model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyPayment(string gatewayOrderId, string gatewayPaymentId, string signature, long orderId)
    {
        var success = await _apiService.VerifyGatewayPaymentAsync(gatewayOrderId, gatewayPaymentId, signature);

        if (!success)
            return BadRequest(new { ErrorKey = "PaymentVerificationFailed" });

        return Ok(new
        {
            Success = true,
            RedirectUrl = Url.Action("Details", "Orders", new { id = orderId })
        });
    }
}