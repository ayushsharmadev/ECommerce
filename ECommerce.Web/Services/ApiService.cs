using ECommerce.Web.Areas.Admin.ViewModels;
using ECommerce.Web.Areas.Admin.ViewModels.Products;
using ECommerce.Web.Models.Authentication;
using ECommerce.Web.Models.Common;
using ECommerce.Web.Models.Requests;
using ECommerce.Web.ViewModels.Account;
using ECommerce.Web.ViewModels.Address;
using ECommerce.Web.ViewModels.Admin;
using ECommerce.Web.ViewModels.Cart;
using ECommerce.Web.ViewModels.Category;
using ECommerce.Web.ViewModels.CheckOut;
using ECommerce.Web.ViewModels.Localization;
using ECommerce.Web.ViewModels.Order;
using ECommerce.Web.ViewModels.Product;
using ECommerce.Web.ViewModels.Profile;
using ECommerce.Web.ViewModels.Wishlist;
using System.Net.Http.Json;

namespace ECommerce.Web.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    private sealed class LanguageApiError
    {
        public string ErrorKey { get; set; } = string.Empty;
    }
    private sealed class AdminActionError
    {
        public string ErrorKey { get; set; } = string.Empty;
    }

    public async Task<T?> GetAsync<T>(string endpoint)
    {
        return await _httpClient.GetFromJsonAsync<T>(endpoint);
    }

    public async Task<List<CategoryViewModel>> GetCategoriesAsync()
    {
        
        var response = await _httpClient.GetFromJsonAsync<List<CategoryViewModel>>("api/categories");
        return response ?? new List<CategoryViewModel>();
    }

    public async Task<ProductViewModel?> GetProductByIdAsync(int id)
    {
        
        return await _httpClient.GetFromJsonAsync<ProductViewModel>($"api/products/{id}");
    }

    public async Task<HttpResponseMessage> AddToCartAsync(AddToCartRequest request)
    {
        
        return await _httpClient.PostAsJsonAsync("api/cart/items", request);
    }

    public async Task<CartViewModel?> GetCartAsync()
    {
        
        return await _httpClient.GetFromJsonAsync<CartViewModel>("api/cart");
    }

    public async Task UpdateCartAsync(UpdateCartRequest request)
    {
        
        await _httpClient.PutAsJsonAsync("api/cart/update", request);
    }

    public async Task RemoveCartItemAsync(int productId)
    {
        
        await _httpClient.DeleteAsync($"api/cart/remove/{productId}");
    }

    public async Task CheckoutAsync(long addressId)
    {
        
        await _httpClient.PostAsJsonAsync("api/cart/checkout", new { AddressId = addressId });
    }

    public async Task<PagedResult<OrderViewModel>> GetOrdersAsync(int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        return await _httpClient.GetFromJsonAsync<PagedResult<OrderViewModel>>(
            $"api/orders?page={page}&pageSize={pageSize}")
            ?? new PagedResult<OrderViewModel>
            {
                PageNumber = page,
                PageSize = pageSize
            };
    }

    public async Task<OrderDetailsViewModel?> GetOrderByIdAsync(int id)
    {
        
        return await _httpClient.GetFromJsonAsync<OrderDetailsViewModel>($"api/orders/{id}/details");
    }

    public async Task<AuthResponse?> LoginAsync(LoginViewModel model)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/auth/login", model);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            return null;

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (result != null && !string.IsNullOrWhiteSpace(result.ErrorMessage))
                return result;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AuthResponse>()
            ?? throw new System.Text.Json.JsonException("InvalidAuthResponse");
    }

    public async Task<AuthResponse?> RefreshTokenAsync(string refreshToken)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/auth/refresh", new { RefreshToken = refreshToken });

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<AuthResponse>()
            ?? throw new System.Text.Json.JsonException("InvalidAuthResponse");
    }

    public async Task RevokeRefreshTokenAsync(string refreshToken)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/auth/revoke", new { RefreshToken = refreshToken });
        response.EnsureSuccessStatusCode();
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterViewModel model)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/auth/register", model);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest ||
           response.StatusCode == System.Net.HttpStatusCode.Conflict)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<AuthResponse>();
    }

    public async Task<DashboardViewModel?> GetDashboardAsync()
    {
        
        var response = await _httpClient.GetAsync("api/admin/dashboard");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<DashboardViewModel>();
    }

    public async Task ForgotPasswordAsync(ForgotPasswordViewModel model)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/auth/forgot-password", model);
        response.EnsureSuccessStatusCode();
    }

    public async Task ResetPasswordAsync(ResetPasswordViewModel model)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/auth/reset-password", model);
        response.EnsureSuccessStatusCode();
    }

    public async Task<ProfileViewModel?> GetProfileAsync()
    {
        
        return await _httpClient.GetFromJsonAsync<ProfileViewModel>("api/auth/profile");
    }

    public async Task UpdateProfileAsync(ProfileViewModel model)
    {
        
        await _httpClient.PutAsJsonAsync("api/auth/profile", model);
    }

    public async Task<List<UserAddressViewModel>> GetAddressesAsync()
    {
        
        return await _httpClient.GetFromJsonAsync<List<UserAddressViewModel>>("api/address") ?? [];
    }

    public async Task AddAddressAsync(UserAddressViewModel model)
    {
        
        await _httpClient.PostAsJsonAsync("api/address", model);
    }

    public async Task SetDefaultAddressAsync(long addressId)
    {
        
        await _httpClient.PostAsync($"api/address/{addressId}/default", null);
    }

    public async Task DeleteAddressAsync(long addressId)
    {
        
        await _httpClient.DeleteAsync($"api/address/{addressId}");
    }

    public async Task<List<WishlistItemViewModel>> GetWishlistAsync()
    {
        
        return await _httpClient.GetFromJsonAsync<List<WishlistItemViewModel>>("api/wishlist") ?? [];
    }

    public async Task AddToWishlistAsync(long productId)
    {
        
        await _httpClient.PostAsync($"api/wishlist/{productId}", null);
    }

    public async Task RemoveFromWishlistAsync(long productId)
    {
        
        await _httpClient.DeleteAsync($"api/wishlist/{productId}");
    }

    public async Task<List<LanguageViewModel>> GetLanguagesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<LanguageViewModel>>("api/languages") ?? [];
    }

    public async Task CreateLanguageAsync(LanguageViewModel model)
    {
        
        await _httpClient.PostAsJsonAsync("api/languages", model);
    }

    public async Task<string> TranslateAsync(string key, string cultureCode)
    {
        return await _httpClient.GetStringAsync(
            $"api/translations/translate?key={Uri.EscapeDataString(key)}&cultureCode={cultureCode}");
    }

    public async Task<AdminDashboardViewModel> GetAdminDashboardAsync()
    {
        
        return await _httpClient.GetFromJsonAsync<AdminDashboardViewModel>("api/admin/dashboard")
            ?? new AdminDashboardViewModel();
    }

    public async Task<PagedResult<AdminProductListViewModel>> GetAdminProductsAsync(
        int page = 1, int pageSize = 10, string? search = null)
    {
        
        var url = $"api/admin/products?page={page}&pageSize={pageSize}";

        if (!string.IsNullOrWhiteSpace(search))
        {
            url += $"&search={search}";
        }

        return await _httpClient.GetFromJsonAsync<PagedResult<AdminProductListViewModel>>(url)
            ?? new PagedResult<AdminProductListViewModel>();
    }

    public async Task CreateProductAsync(AdminCreateProductViewModel model)
    {
        
        await _httpClient.PostAsJsonAsync("api/admin/products", model);
    }

    public async Task<AdminCreateProductViewModel?> GetProductForEditAsync(long id)
    {
        
        return await _httpClient.GetFromJsonAsync<AdminCreateProductViewModel>($"api/admin/products/{id}");
    }

    public async Task DeleteAdminProductAsync(long id)
    {
        
        await _httpClient.DeleteAsync($"api/admin/products/{id}");
    }

    public async Task UpdateProductAsync(long id, AdminEditProductViewModel model)
    {
        

        using var response = await _httpClient.PutAsJsonAsync(
            $"api/admin/products/{id}",
            new
            {
                model.CategoryId,
                model.Name,
                model.Description,
                model.Price,
                model.StockQuantity,
                model.SKU,
                model.DiscountPercentage,
                model.IsFeatured,
                model.ImageUrl
            });

        response.EnsureSuccessStatusCode();
    }

    public async Task<List<AdminTranslationViewModel>> GetTranslationsAsync()
    {
        
        return await _httpClient.GetFromJsonAsync<List<AdminTranslationViewModel>>("api/admin/translations") ?? [];
    }

    public async Task<List<AdminLanguageKeyViewModel>> GetLanguageKeysAsync()
    {
        
        return await _httpClient.GetFromJsonAsync<List<AdminLanguageKeyViewModel>>("api/admin/languagekeys") ?? [];
    }

    public async Task CreateLanguageKeyAsync(CreateLanguageKeyViewModel model)
    {
        
        await _httpClient.PostAsJsonAsync("api/admin/languagekeys", model);
    }

    public async Task<List<AdminCategoryViewModel>> GetAdminCategoriesAsync()
    {
        
        return await _httpClient.GetFromJsonAsync<List<AdminCategoryViewModel>>("api/admin/categories") ?? [];
    }

    public async Task CreateCategoryAsync(AdminCategoryViewModel model)
    {
        
        await _httpClient.PostAsJsonAsync("api/admin/categories", model);
    }

    public async Task<PagedResult<AdminOrderViewModel>> GetAdminOrdersAsync(int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return await _httpClient.GetFromJsonAsync<PagedResult<AdminOrderViewModel>>(
            $"api/admin/orders?page={page}&pageSize={pageSize}")
            ?? new PagedResult<AdminOrderViewModel>
            {
                PageNumber = page,
                PageSize = pageSize
            };
    }

    public async Task<List<AdminUserViewModel>> GetAdminUsersAsync()
    {
        
        return await _httpClient.GetFromJsonAsync<List<AdminUserViewModel>>("api/admin/users") ?? [];
    }

    public async Task<string?> ToggleUserStatusAsync(long id)
    {
        using var response = await _httpClient.PostAsync($"api/admin/users/{id}/toggle-status", null);

        if (response.IsSuccessStatusCode)
            return null;

        if (response.StatusCode == System.Net.HttpStatusCode.Conflict ||
            response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            var error = await response.Content.ReadFromJsonAsync<AdminActionError>();
            return error?.ErrorKey ?? "AdminActionFailed";
        }

        response.EnsureSuccessStatusCode();
        return null;
    }

    public async Task<string?> MakeAdminAsync(long id)
    {
        using var response = await _httpClient.PostAsync($"api/admin/users/{id}/make-admin", null);

        if (response.IsSuccessStatusCode)
            return null;

        if (response.StatusCode == System.Net.HttpStatusCode.Conflict ||
            response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            var error = await response.Content.ReadFromJsonAsync<AdminActionError>();
            return error?.ErrorKey ?? "AdminActionFailed";
        }

        response.EnsureSuccessStatusCode();
        return null;
    }

    public async Task UpdateOrderStatusAsync(long id, string status, string? reason, DateTime? expectedDeliveryDate)
    {
        
        await _httpClient.PutAsJsonAsync(
            $"api/admin/orders/{id}/status",
            new
            {
                Status = status,
                Reason = reason,
                ExpectedDeliveryDate = expectedDeliveryDate
            });
    }

    public async Task<AdminOrderDetailsViewModel?> GetAdminOrderDetailsAsync(long id)
    {
        
        return await _httpClient.GetFromJsonAsync<AdminOrderDetailsViewModel>($"api/admin/orders/{id}");
    }

    public async Task<AdminCategoryViewModel?> GetCategoryAsync(long id)
    {
        
        return await _httpClient.GetFromJsonAsync<AdminCategoryViewModel>($"api/categories/{id}");
    }

    public async Task UpdateCategoryAsync(long id, AdminCategoryViewModel model)
    {
        
        using var response = await _httpClient.PutAsJsonAsync($"api/categories/{id}", model);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteCategoryAsync(long id)
    {
        
        using var response = await _httpClient.DeleteAsync($"api/categories/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<TranslationEditorViewModel?> GetTranslationForEditAsync(long id)
    {
        
        using var response = await _httpClient.GetAsync($"api/admin/translations/{id}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TranslationEditorViewModel>();
    }

    public async Task<string?> SaveTranslationAsync(TranslationEditorViewModel model)
    {
        
        var payload = new
        {
            model.LanguageId,
            model.LanguageKeyId,
            model.Value
        };

        using var response = model.Id == 0
            ? await _httpClient.PostAsJsonAsync("api/admin/translations", payload)
            : await _httpClient.PutAsJsonAsync($"api/admin/translations/{model.Id}", payload);

        if (response.IsSuccessStatusCode)
            return null;

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest ||
           response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            try
            {
                var error = await response.Content.ReadFromJsonAsync<TranslationApiError>();
                return error?.ErrorKey ?? "SaveFailed";
            }
            catch (System.Text.Json.JsonException)
            {
                return "SaveFailed";
            }
        }

        response.EnsureSuccessStatusCode();
        return null;
    }

    private sealed class TranslationApiError
    {
        public string ErrorKey { get; set; } = string.Empty;
    }

    public async Task<TranslationPageViewModel> GetTranslationsPageAsync(int page = 1, int pageSize = 20, string? search = null, long? languageId = null)
    {
        

        var url = $"api/admin/translations/page?page={page}&pageSize={pageSize}";

        if (!string.IsNullOrWhiteSpace(search))
            url += $"&search={Uri.EscapeDataString(search)}";

        if (languageId.HasValue && languageId.Value > 0)
            url += $"&languageId={languageId.Value}";

        return await _httpClient.GetFromJsonAsync<TranslationPageViewModel>(url)
            ?? new TranslationPageViewModel();
    }

    public async Task<List<LanguageViewModel>> GetAdminLanguagesAsync()
    {
        
        return await _httpClient
            .GetFromJsonAsync<List<LanguageViewModel>>("api/admin/languages") ?? [];
    }


    public async Task<string?> CreateAdminLanguageAsync(LanguageViewModel model)
    {
        

        using var response = await _httpClient.PostAsJsonAsync("api/admin/languages", new
        {
            model.Name,
            model.CultureCode
        });

        if (response.IsSuccessStatusCode)
            return null;

        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            return "LanguageAlreadyExists";

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            return "InvalidLanguageDetails";

        response.EnsureSuccessStatusCode();
        return null;
    }

    public async Task<string?> SetLanguageStatusAsync(long id, bool isActive)
    {
        

        using var response = await _httpClient.PostAsJsonAsync(
            $"api/admin/languages/{id}/status", new { IsActive = isActive });

        if (response.IsSuccessStatusCode)
            return null;

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            try
            {
                var error = await response.Content.ReadFromJsonAsync<LanguageApiError>();
                return error?.ErrorKey ?? "LanguageStatusUpdateFailed";
            }
            catch (System.Text.Json.JsonException)
            {
                return "LanguageStatusUpdateFailed";
            }
        }

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return "LanguageNotFound";

        response.EnsureSuccessStatusCode();
        return null;
    }

    public async Task<LanguageImportResultViewModel> ImportLanguageTranslationsAsync(long id)
    {
        

        using var response = await _httpClient.PostAsync(
            $"api/admin/languages/{id}/translate-missing", null);

        if (response.IsSuccessStatusCode ||
           response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.Content.ReadFromJsonAsync<LanguageImportResultViewModel>()
                ?? new LanguageImportResultViewModel
                {
                    ErrorKey = "TranslationImportFailed"
                };
        }

        response.EnsureSuccessStatusCode();

        return new LanguageImportResultViewModel
        {
            ErrorKey = "TranslationImportFailed"
        };
    }

    public async Task<LanguageTranslationStatusViewModel> GetLanguageTranslationStatusAsync(long id)
    {
        

        using var response = await _httpClient.GetAsync(
            $"api/admin/languages/{id}/translation-status");

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<LanguageTranslationStatusViewModel>()
            ?? throw new InvalidOperationException(
                "Unable to retrieve language translation status.");
    }

    public async Task<CheckoutStartResultViewModel> StartGatewayPaymentAsync(long addressId, Guid checkoutAttemptId)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/payments/start", new
        {
            AddressId = addressId,
            CheckoutAttemptId = checkoutAttemptId
        });

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CheckoutStartResultViewModel>()
            ?? throw new System.Text.Json.JsonException("InvalidCheckoutResponse");
    }

    public async Task<bool> VerifyGatewayPaymentAsync(string gatewayOrderId, string gatewayPaymentId, string signature)
    {
        

        using var response = await _httpClient.PostAsJsonAsync(
            "api/payments/verify",
            new
            {
                GatewayOrderId = gatewayOrderId,
                GatewayPaymentId = gatewayPaymentId,
                Signature = signature
            });

        if (response.IsSuccessStatusCode)
            return true;

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            return false;

        response.EnsureSuccessStatusCode();
        return false;
    }

    public async Task<OrderPaymentStatusViewModel?> GetOrderPaymentStatusAsync(long orderId)
    {
        

        using var response = await _httpClient.GetAsync($"api/payments/orders/{orderId}/status");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<OrderPaymentStatusViewModel>();
    }

    public async Task<T?> TryGetAsync<T>(string endpoint, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
            if (!response.IsSuccessStatusCode) return default;
            return await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
        }
        catch (HttpRequestException)
        {
            return default;
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return default;
        }
        catch (System.Text.Json.JsonException)
        {
            return default;
        }
    }


}
