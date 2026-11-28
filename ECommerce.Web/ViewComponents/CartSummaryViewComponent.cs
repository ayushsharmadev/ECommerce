using ECommerce.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.ViewComponents;

public class CartSummaryViewComponent
    : ViewComponent
{
    private readonly ApiService _apiService;

    public CartSummaryViewComponent(
        ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IViewComponentResult>
        InvokeAsync()
    {
        try
        {
            var cart =
                await _apiService.GetCartAsync();

            return View(
                cart?.TotalItems ?? 0);
        }
        catch
        {
            return View(0);
        }
    }
}