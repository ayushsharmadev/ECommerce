using ECommerce.Web.Middleware;
using ECommerce.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.OpenTelemetry;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


if (!string.IsNullOrWhiteSpace(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
{
    builder.UseMicrosoftOpenTelemetry();
}

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
});


builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "__Host-ECommerce.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.Path = "/";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = false;
    });

builder.Services.AddAuthorization();

// Local Development: Reads "https://localhost:7075/" from appsettings.Development.json
// Azure Production: Overridden automatically by Azure Environment Variable "ApiSettings__BaseUrl"
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"];

// Fallback for local testing if appsettings.Development.json is missing:
// var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7075/";

if (string.IsNullOrWhiteSpace(apiBaseUrl))
{
    throw new InvalidOperationException("ApiSettings:BaseUrl is not configured.");
}

builder.Services.AddTransient<ApiAuthorizationHandler>();

builder.Services.AddHttpClient<ApiService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
})
.AddHttpMessageHandler<ApiAuthorizationHandler>();

builder.Services.AddHttpClient("AuthRefresh", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
});


builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<LocalizationService>();

builder.Services.AddMemoryCache();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseMiddleware<JwtSessionMiddleware>();
app.UseAuthorization();

app.MapStaticAssets();


app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
