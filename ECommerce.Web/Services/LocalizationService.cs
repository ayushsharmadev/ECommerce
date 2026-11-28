namespace ECommerce.Web.Services;

public class LocalizationService
{
    private readonly ApiService _apiService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public LocalizationService(ApiService apiService, IHttpContextAccessor httpContextAccessor)
    {
        _apiService = apiService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<string> T(string key)
    {
        var culture = _httpContextAccessor.HttpContext?.Request.Cookies["culture"] ?? "en-US";

        try
        {
            return await _apiService.TranslateAsync(key, culture);
        }
        catch
        {
            return key;
        }
    }
}