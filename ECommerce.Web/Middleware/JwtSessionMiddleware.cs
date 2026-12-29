using ECommerce.Web.Models.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;

namespace ECommerce.Web.Middleware;

public sealed class JwtSessionMiddleware
{
    public const string AccessTokenItemKey = "ECommerce.AccessToken";
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtSessionMiddleware> _logger;

    public JwtSessionMiddleware(RequestDelegate next, ILogger<JwtSessionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IHttpClientFactory httpClientFactory)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            await _next(context);
            return;
        }

        var accessToken = context.Request.Cookies["access_token"];
        var refreshToken = context.Request.Cookies["refresh_token"];

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            await ClearSessionAsync(context);
            await _next(context);
            return;
        }

        if (RequiresRefresh(accessToken))
        {
            try
            {
                var client = httpClientFactory.CreateClient("AuthRefresh");
                using var response = await client.PostAsJsonAsync("api/auth/refresh",
                    new { RefreshToken = refreshToken }, context.RequestAborted);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    await ClearSessionAsync(context);
                    await _next(context);
                    return;
                }

                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<AuthResponse>(
                    cancellationToken: context.RequestAborted);

                if (result == null || string.IsNullOrWhiteSpace(result.Token) ||
                    string.IsNullOrWhiteSpace(result.RefreshToken) ||
                    string.IsNullOrWhiteSpace(result.Email) ||
                    string.IsNullOrWhiteSpace(result.Role))
                    throw new System.Text.Json.JsonException("InvalidAuthResponse");

                var cookieOptions = CreateTokenCookieOptions();
                context.Response.Cookies.Append("access_token", result.Token, cookieOptions);
                context.Response.Cookies.Append("refresh_token", result.RefreshToken, cookieOptions);
                context.Items[AccessTokenItemKey] = result.Token;

                var claims = new List<Claim>
                {
                    new(ClaimTypes.Name, result.Email),
                    new(ClaimTypes.Email, result.Email),
                    new(ClaimTypes.Role, result.Role)
                };

                var principal = new ClaimsPrincipal(
                    new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

                await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                context.User = principal;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Authentication refresh service unavailable");
                // Keep the current session; do not treat an API outage as invalid credentials.
            }
            catch (System.Text.Json.JsonException ex)
            {
                _logger.LogError(ex, "Invalid authentication refresh response");
                await ClearSessionAsync(context);
            }
        }

        await _next(context);
    }

    private static bool RequiresRefresh(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return true;

        var handler = new JwtSecurityTokenHandler();
        if (!handler.CanReadToken(token))
            return true;

        var jwt = handler.ReadJwtToken(token);
        return jwt.ValidTo <= DateTime.UtcNow.AddMinutes(2);
    }

    private static CookieOptions CreateTokenCookieOptions()
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/",
            MaxAge = TimeSpan.FromDays(7)
        };
    }

    private static async Task ClearSessionAsync(HttpContext context)
    {
        context.Response.Cookies.Delete("access_token");
        context.Response.Cookies.Delete("refresh_token");
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        context.User = new ClaimsPrincipal(new ClaimsIdentity());
    }
}