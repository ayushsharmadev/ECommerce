using ECommerce.Web.Middleware;
using System.Net.Http.Headers;

namespace ECommerce.Web.Services;

public sealed class ApiAuthorizationHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ApiAuthorizationHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var context = _httpContextAccessor.HttpContext;

        if (context != null)
        {
            var token = context.Items[JwtSessionMiddleware.AccessTokenItemKey] as string
                ?? context.Request.Cookies["access_token"];

            if (!string.IsNullOrWhiteSpace(token) && request.Headers.Authorization == null)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return base.SendAsync(request, cancellationToken);
    }
}