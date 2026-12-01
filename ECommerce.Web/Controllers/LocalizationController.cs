using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

[AllowAnonymous]
public class LocalizationController : Controller
{
    public IActionResult SetLanguage(string culture)
    {
        Response.Cookies.Append(
            "culture",
            culture,
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                HttpOnly = true,
                IsEssential = true,
                Secure = Request.IsHttps
            });

        var returnUrl = Request.Headers["Referer"].ToString();

        if (string.IsNullOrWhiteSpace(returnUrl))
            return RedirectToAction("Index", "Home");

        return Redirect(returnUrl);
    }
}