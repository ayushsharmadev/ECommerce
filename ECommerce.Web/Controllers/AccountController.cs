using ECommerce.Web.Services;
using ECommerce.Web.ViewModels.Account;
using ECommerce.Web.ViewModels.Address;
using ECommerce.Web.ViewModels.Profile;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.Web.Controllers;

[Authorize]
public class AccountController : Controller
{
    private readonly ApiService _apiService;
    private readonly LocalizationService _localizer;
    private readonly IWebHostEnvironment _environment;

    private readonly ILogger<AccountController> _logger;

    public AccountController(ApiService apiService, IWebHostEnvironment environment, ILogger<AccountController> logger, LocalizationService localizer)
    {
        _apiService = apiService;
        _environment = environment;
        _logger = logger;
        _localizer = localizer;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        ECommerce.Web.Models.Authentication.AuthResponse? result;

        try
        {
            result = await _apiService.LoginAsync(model);
        }
        catch (Exception ex) when (ApiAvailability.IsUnavailable(ex))
        {
            _logger.LogWarning(ex, "Authentication service unavailable");
            ModelState.AddModelError(string.Empty, await _localizer.T("LoginServiceUnavailable"));
            return View(model);
        }

        if (result is null)
        {
            ModelState.AddModelError(
                string.Empty,
                await _localizer.T("InvalidCredentials"));

            return View(model);
        }

        if (!string.IsNullOrWhiteSpace(result.ErrorMessage))
        {
            ModelState.AddModelError(
                string.Empty,
                await _localizer.T(result.ErrorMessage));

            return View(model);
        }

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/",
            MaxAge = TimeSpan.FromDays(7)
        };

        Response.Cookies.Append("access_token", result.Token, cookieOptions);
        Response.Cookies.Append("refresh_token", result.RefreshToken, cookieOptions);

        var claims = new List<Claim>
         {
             new Claim(ClaimTypes.Email, result.Email),
             new Claim(ClaimTypes.Name, result.Email),
             new Claim(ClaimTypes.Role, result.Role)
         };


        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        if (result.Role == "Admin")
        {
            return RedirectToAction(
                "Index",
                "Dashboard",
                new { area = "Admin" });
        }

        return RedirectToAction(
            "Index",
            "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        ECommerce.Web.Models.Authentication.AuthResponse? result;

        try
        {
            result = await _apiService.RegisterAsync(model);
        }
        catch (Exception ex) when (ApiAvailability.IsUnavailable(ex))
        {
            _logger.LogWarning(ex, "Registration service unavailable");
            ModelState.AddModelError(string.Empty, await _localizer.T("RegistrationServiceUnavailable"));
            return View(model);
        }

        if (result == null)
        {
            ModelState.AddModelError(string.Empty, await _localizer.T("RegistrationFailed"));
            return View(model);
        }

        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = Request.Cookies["refresh_token"];

        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            try
            {
                await _apiService.RevokeRefreshTokenAsync(refreshToken);
            }
            catch (Exception ex) when (ApiAvailability.IsUnavailable(ex))
            {
                _logger.LogWarning(ex, "Refresh token revocation unavailable during logout");
            }
        }

        Response.Cookies.Delete("access_token");
        Response.Cookies.Delete("refresh_token");

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _apiService.ForgotPasswordAsync(model);
        }
        catch (Exception ex) when (ApiAvailability.IsUnavailable(ex))
        {
            _logger.LogWarning(ex, "Password reset request unavailable");
            ModelState.AddModelError(string.Empty, await _localizer.T("ServiceTemporarilyUnavailable"));
            return View(model);
        }

        TempData["Success"] = "Reset token generated.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ResetPassword(string email, string token)
    {
        var model = new ResetPasswordViewModel
        {
            Email = email,
            Token = token
        };

        return View(model);
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.NewPassword != model.ConfirmPassword)
        {
            ModelState.AddModelError(string.Empty, await _localizer.T("PasswordsDoNotMatch"));
            return View(model);
        }

        try
        {
            await _apiService.ResetPasswordAsync(model);
        }
        catch (Exception ex) when (ApiAvailability.IsUnavailable(ex))
        {
            _logger.LogWarning(ex, "Password reset service unavailable");
            ModelState.AddModelError(string.Empty, await _localizer.T("ServiceTemporarilyUnavailable"));
            return View(model);
        }

        TempData["Success"] = "Password reset successful.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var profile = await _apiService.GetProfileAsync();

        if (profile == null)
        {
            return RedirectToAction(nameof(Login));
        }

        return View(profile);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.ProfileImage != null)
        {
            var uploadFolder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "profiles");

            Directory.CreateDirectory(uploadFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.ProfileImage.FileName)}";
            var filePath = Path.Combine(uploadFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await model.ProfileImage.CopyToAsync(stream);

            model.ProfileImageUrl = $"/uploads/profiles/{fileName}";
        }

        await _apiService.UpdateProfileAsync(model);

        TempData["Success"] = "Profile updated successfully.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public async Task<IActionResult> Addresses()
    {
        var addresses = await _apiService.GetAddressesAsync();
        return View(addresses);
    }

    [HttpGet]
    public IActionResult AddAddress()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAddress(UserAddressViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _apiService.AddAddressAsync(model);
        return RedirectToAction(nameof(Addresses));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDefaultAddress(long id)
    {
        await _apiService.SetDefaultAddressAsync(id);
        return RedirectToAction(nameof(Addresses));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAddress(long id)
    {
        await _apiService.DeleteAddressAsync(id);
        return RedirectToAction(nameof(Addresses));
    }
}
