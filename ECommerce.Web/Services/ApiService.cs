using ECommerce.Web.Models.Authentication;
using ECommerce.Web.Models.Requests;
using ECommerce.Web.ViewModels.Account;
using ECommerce.Web.ViewModels.Address;
using ECommerce.Web.ViewModels.Admin;
using ECommerce.Web.ViewModels.Cart;
using ECommerce.Web.ViewModels.Category;
using ECommerce.Web.ViewModels.Localization;
using ECommerce.Web.ViewModels.Order;
using ECommerce.Web.ViewModels.Product;
using ECommerce.Web.ViewModels.Profile  ;
using ECommerce.Web.ViewModels.Wishlist;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ECommerce.Web.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ApiService(
     HttpClient httpClient,
     IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    private void SetAuthorizationHeader()
    {
        var token =
            _httpContextAccessor
                .HttpContext?
                .Request
                .Cookies["access_token"];

        _httpClient.DefaultRequestHeaders.Authorization = null;

        if (!string.IsNullOrWhiteSpace(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token);
        }
    }

    public async Task<T?>GetAsync<T>(string endpoint)
    {
        return await _httpClient
            .GetFromJsonAsync<T>(endpoint);
    }

    public async Task<List<CategoryViewModel>> GetCategoriesAsync()
    {
        SetAuthorizationHeader();
        var response =
            await _httpClient.GetFromJsonAsync<List<CategoryViewModel>>("api/categories");

        return response ?? new List<CategoryViewModel>();
    }
    public async Task<ProductViewModel?> GetProductByIdAsync(int id)
    {
        SetAuthorizationHeader();
        return await _httpClient.GetFromJsonAsync<ProductViewModel>(
            $"api/products/{id}");
    }

    public async Task<HttpResponseMessage> AddToCartAsync(
    AddToCartRequest request)
    {
        SetAuthorizationHeader();
        return await _httpClient.PostAsJsonAsync(
           "api/cart/items",
            request);
    }

    public async Task<CartViewModel?> GetCartAsync()
    {
        SetAuthorizationHeader();
        return await _httpClient.GetFromJsonAsync<CartViewModel>(
            "api/cart");
    }

    public async Task UpdateCartAsync(
    UpdateCartRequest request)
    {
        SetAuthorizationHeader();
        await _httpClient.PutAsJsonAsync(
            "api/cart/update",
            request);
    }

    public async Task RemoveCartItemAsync(
    int productId)
    {
        SetAuthorizationHeader();
        await _httpClient.DeleteAsync(
            $"api/cart/remove/{productId}");
    }

    public async Task CheckoutAsync(
    long addressId)
    {
        SetAuthorizationHeader();

        await _httpClient.PostAsJsonAsync(
            "api/cart/checkout",
            new
            {
                AddressId = addressId
            });
    }

    public async Task<List<OrderViewModel>> GetOrdersAsync()
    {
        SetAuthorizationHeader();
        return await _httpClient
            .GetFromJsonAsync<List<OrderViewModel>>(
                "api/orders")
            ?? [];
    }

    public async Task<OrderDetailsViewModel?>
  GetOrderByIdAsync(int id)
    {
        SetAuthorizationHeader();

        return await _httpClient
            .GetFromJsonAsync<OrderDetailsViewModel>(
                $"api/orders/{id}/details");
    }
    public async Task<AuthResponse?> LoginAsync(
    LoginViewModel model)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/auth/login",
            model);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content
            .ReadFromJsonAsync<AuthResponse>();
    }

    public async Task<AuthResponse?> RegisterAsync(
        RegisterViewModel model)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/auth/register",
            model);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content
            .ReadFromJsonAsync<AuthResponse>();
    }

    public async Task<DashboardViewModel?> GetDashboardAsync()
    {
        SetAuthorizationHeader();
        var response =
    await _httpClient.GetAsync(
        "api/admin/dashboard");

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content
            .ReadFromJsonAsync<DashboardViewModel>();
    }

    public async Task ForgotPasswordAsync(
    ForgotPasswordViewModel model)
    {
        await _httpClient.PostAsJsonAsync(
            "api/auth/forgot-password",
            model);
    }

    public async Task ResetPasswordAsync(
    ResetPasswordViewModel model)
    {
        await _httpClient.PostAsJsonAsync(
            "api/auth/reset-password",
            model);
    }

    public async Task<ProfileViewModel?>
GetProfileAsync()
    {
        SetAuthorizationHeader();

        return await _httpClient
            .GetFromJsonAsync<ProfileViewModel>(
                "api/auth/profile");
    }

    public async Task UpdateProfileAsync(
    ProfileViewModel model)
    {
        SetAuthorizationHeader();

        await _httpClient.PutAsJsonAsync(
            "api/auth/profile",
            model);
    }

    public async Task<List<UserAddressViewModel>>
GetAddressesAsync()
    {
        SetAuthorizationHeader();

        return await _httpClient
            .GetFromJsonAsync<
                List<UserAddressViewModel>>(
                    "api/address")
               ?? [];
    }

    public async Task AddAddressAsync(
    UserAddressViewModel model)
    {
        SetAuthorizationHeader();

        await _httpClient.PostAsJsonAsync(
            "api/address",
            model);
    }

    public async Task SetDefaultAddressAsync(
    long addressId)
    {
        SetAuthorizationHeader();

        await _httpClient.PostAsync(
            $"api/address/{addressId}/default",
            null);
    }

    public async Task DeleteAddressAsync(
    long addressId)
    {
        SetAuthorizationHeader();

        await _httpClient.DeleteAsync(
            $"api/address/{addressId}");
    }


    public async Task<List<WishlistItemViewModel>>
GetWishlistAsync()
    {
        SetAuthorizationHeader();

        return await _httpClient
            .GetFromJsonAsync<
                List<WishlistItemViewModel>>(
                    "api/wishlist")
            ?? [];
    }
    public async Task AddToWishlistAsync(
    long productId)
    {
        SetAuthorizationHeader();

        await _httpClient.PostAsync(
            $"api/wishlist/{productId}",
            null);
    }

    public async Task RemoveFromWishlistAsync(
    long productId)
    {
        SetAuthorizationHeader();

        await _httpClient.DeleteAsync(
            $"api/wishlist/{productId}");
    }

    public async Task<List<LanguageViewModel>> GetLanguagesAsync()
    {

        return await _httpClient
            .GetFromJsonAsync<List<LanguageViewModel>>(
                "api/languages")
            ?? [];
    }

    public async Task CreateLanguageAsync(LanguageViewModel model)
    {
        SetAuthorizationHeader();

        await _httpClient.PostAsJsonAsync(
            "api/languages",
            model);
    }
    public async Task<string> TranslateAsync(string key, string cultureCode)
    {
        return await _httpClient.GetStringAsync(
            $"api/translations/translate?key={Uri.EscapeDataString(key)}&cultureCode={cultureCode}");
    }

}
