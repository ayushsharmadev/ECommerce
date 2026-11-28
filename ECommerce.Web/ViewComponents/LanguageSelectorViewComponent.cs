using ECommerce.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.ViewComponents;

public class LanguageSelectorViewComponent
    : ViewComponent
{
    private readonly ApiService _apiService;

    public LanguageSelectorViewComponent(
        ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IViewComponentResult>
        InvokeAsync()
    {
        var languages =
            await _apiService
                .GetLanguagesAsync();

        return View(languages);
    }
}