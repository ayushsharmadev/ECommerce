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

        return View(new CheckoutViewModel
        {
            Addresses = addresses,
            TotalAmount = cart?.GrandTotal ?? 0,
            SelectedAddressId = addresses.FirstOrDefault(x => x.IsDefault)?.Id ?? 0,
            CheckoutAttemptId = Guid.NewGuid()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
    {
        if (model.SelectedAddressId <= 0 || model.CheckoutAttemptId == Guid.Empty)
        {
            ModelState.AddModelError(string.Empty, await _localizer.T("InvalidCheckoutRequest"));
            return await ReturnCheckoutViewAsync(model);
        }

        try
        {
            var result = await _apiService.StartGatewayPaymentAsync(model.SelectedAddressId, model.CheckoutAttemptId);

            if (result.Status == "Ready" && result.Checkout != null)
                return View("Pay", result.Checkout);

            if (result.Status == "AlreadyPaid" && result.OrderId.HasValue)
                return RedirectToAction("Details", "Orders", new { id = result.OrderId.Value });

            var errorKey = result.ErrorKey ?? "CheckoutInitializationPending";
            ModelState.AddModelError(string.Empty, await _localizer.T(errorKey));
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, await _localizer.T("PaymentInitializationFailed"));
        }

        return await ReturnCheckoutViewAsync(model);
    }

    private async Task<IActionResult> ReturnCheckoutViewAsync(CheckoutViewModel model)
    {
        model.Addresses = await _apiService.GetAddressesAsync();
        model.TotalAmount = (await _apiService.GetCartAsync())?.GrandTotal ?? 0;
        return View("Index", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyPayment(string gatewayOrderId, string gatewayPaymentId, string signature, long orderId)
    {
        if (orderId <= 0 || string.IsNullOrWhiteSpace(gatewayOrderId) ||
            string.IsNullOrWhiteSpace(gatewayPaymentId) || string.IsNullOrWhiteSpace(signature))
            return BadRequest(new { ErrorKey = "PaymentVerificationFailed" });

        var success = await _apiService.VerifyGatewayPaymentAsync(gatewayOrderId, gatewayPaymentId, signature);

        if (!success)
            return BadRequest(new { ErrorKey = "PaymentVerificationFailed" });

        var paymentStatus = await _apiService.GetOrderPaymentStatusAsync(orderId);

        if (paymentStatus == null || !paymentStatus.IsPaid ||
            paymentStatus.GatewayPaymentId != gatewayPaymentId)
            return Conflict(new { ErrorKey = "PaymentStatusMismatch" });

        return Ok(new
        {
            Success = true,
            RedirectUrl = Url.Action("Details", "Orders", new { id = paymentStatus.OrderId })
        });
    }

}