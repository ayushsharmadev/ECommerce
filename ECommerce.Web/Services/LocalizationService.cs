using System.Collections.Frozen;
using System.Text.RegularExpressions;

namespace ECommerce.Web.Services;

public sealed class LocalizationService
{
    private readonly ApiService _apiService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<LocalizationService> _logger;

    private static readonly FrozenDictionary<string, string> Fallbacks =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Home"] = "Home",
            ["Products"] = "Products",
            ["Categories"] = "Categories",
            ["Cart"] = "Shopping Cart",
            ["Checkout"] = "Checkout",
            ["Login"] = "Sign In",
            ["LoginButton"] = "Sign In",
            ["Register"] = "Create Account",
            ["Logout"] = "Log Out",
            ["Profile"] = "Profile",
            ["MyProfile"] = "My Profile",
            ["MyOrders"] = "My Orders",
            ["MyAddresses"] = "My Addresses",
            ["MyWishlist"] = "My Wishlist",
            ["AdminDashboard"] = "Admin Dashboard",
            ["Dashboard"] = "Dashboard",
            ["TotalProducts"] = "Total Products",
            ["TotalCategories"] = "Total Categories",
            ["TotalUsers"] = "Total Users",
            ["TotalOrders"] = "Total Orders",
            ["TotalRevenue"] = "Total Revenue",
            ["ManageProducts"] = "Manage Products",
            ["ManageCategories"] = "Manage Categories",
            ["ManageOrders"] = "Manage Orders",
            ["ManageUsers"] = "Manage Users",
            ["ManageLocalization"] = "Manage Localization",
            ["Localization"] = "Localization",
            ["Languages"] = "Languages",
            ["LanguageKeys"] = "Language Keys",
            ["Translations"] = "Translations",
            ["ViewStore"] = "View Store",
            ["AdminNavigation"] = "Admin Navigation",
            ["ToggleNavigation"] = "Toggle Navigation",
            ["AddLanguage"] = "Add Language",
            ["AddTranslation"] = "Add Translation",
            ["AddKey"] = "Add Key",
            ["Save"] = "Save",
            ["Cancel"] = "Cancel",
            ["Back"] = "Back",
            ["Edit"] = "Edit",
            ["Delete"] = "Delete",
            ["Actions"] = "Actions",
            ["Price"] = "Price",
            ["Stock"] = "Stock",
            ["Status"] = "Status",
            ["NoDataFound"] = "No data available",
            ["NoProductsAvailable"] = "No products available",
            ["ServiceTemporarilyUnavailable"] = "Some information is temporarily unavailable.",
            ["LoginServiceUnavailable"] = "Sign in is temporarily unavailable. Please try again shortly.",
            ["InvalidCredentials"] = "Invalid email or password.",
            ["AccountInactive"] = "Your account has been deactivated. Please contact support.",
            ["UnexpectedError"] = "Something went wrong. Please try again.",
            ["PremiumShoppingExperience"] = "A premium shopping experience",
            ["SecureAuthentication"] = "Secure authentication",
            ["WishlistSupport"] = "Save your favourite products",
            ["MultipleDeliveryAddresses"] = "Multiple delivery addresses",
            ["FastCheckoutExperience"] = "Fast and convenient checkout",
            ["WelcomeBack"] = "Welcome back",
            ["SignInContinueShopping"] = "Sign in to continue shopping",
            ["EnterYourEmail"] = "Enter your email address",
            ["EnterYourPassword"] = "Enter your password",
            ["ForgotPassword"] = "Forgot password?",
            ["DontHaveAnAccount"] = "Don't have an account?",
            ["StartJourneyPlatform"] = "Start your shopping journey",
            ["CreateAccount"] = "Create account",
            ["JoinPremiumShoppingExperience"] = "Join our shopping community",
            ["FirstName"] = "First name",
            ["LastName"] = "Last name",
            ["Email"] = "Email",
            ["Password"] = "Password",
            ["ConfirmPassword"] = "Confirm password",
            ["AlreadyHaveAnAccount"] = "Already have an account?",
            ["RegistrationFailed"] = "Registration could not be completed.",
            ["RegistrationServiceUnavailable"] = "Registration is temporarily unavailable.",
            ["PasswordsDoNotMatch"] = "Passwords do not match.",
            ["ExploreProductsLater"] = "Please check back shortly.",
            ["NoCategoriesAvailable"] = "No categories are currently available.",
        }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    public LocalizationService(ApiService apiService, IHttpContextAccessor httpContextAccessor, ILogger<LocalizationService> logger)
    {
        _apiService = apiService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<string> T(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return string.Empty;

        var culture = _httpContextAccessor.HttpContext?.Request.Cookies["culture"] ?? "en-US";

        try
        {
            var translation = await _apiService.TranslateAsync(key, culture);
            if (string.IsNullOrWhiteSpace(translation) || translation.Equals(key, StringComparison.OrdinalIgnoreCase))
                return GetFallback(key);
            return translation;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Translation API unavailable. Key: {Key}, Culture: {Culture}", key, culture);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "Translation request timed out. Key: {Key}", key);
        }
        catch (System.Text.Json.JsonException ex)
        {
            _logger.LogWarning(ex, "Invalid translation response. Key: {Key}", key);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Translation lookup failed. Key: {Key}", key);
        }

        return GetFallback(key);
    }

    private static string GetFallback(string key)
    {
        if (Fallbacks.TryGetValue(key, out var value)) return value;
        var readable = key.Replace('_', ' ').Replace('-', ' ');
        readable = Regex.Replace(readable, @"(?<=[a-z0-9])(?=[A-Z])", " ");
        readable = Regex.Replace(readable, @"(?<=[A-Z])(?=[A-Z][a-z])", " ");
        return readable.Trim();
    }
}