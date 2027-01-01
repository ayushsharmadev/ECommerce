using ECommerce.Api.BackgroundServices;
using ECommerce.Api.Middleware;
using ECommerce.Application.Common;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Extensions;
using ECommerce.Infrastructure.Payments;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenTelemetry;
using Serilog;
using System.Security.Claims;
using System.Text;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);


if (!string.IsNullOrWhiteSpace(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
{
    builder.UseMicrosoftOpenTelemetry();
}


builder.Host.UseSerilog();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();

builder.Services.AddInfrastructure  (builder.Configuration);

builder.Services.AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection(JwtSettings.SectionName))
    .ValidateDataAnnotations()
    .Validate(x => Encoding.UTF8.GetByteCount(x.Key) >= 32, "InvalidJwtSigningKey")
    .ValidateOnStart();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var settings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
            ?? throw new InvalidOperationException("InvalidJwtConfiguration");

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = settings.Issuer,
            ValidAudience = settings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var db = context.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                var userIdValue = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!long.TryParse(userIdValue, out var userId) || userId <= 0)
                {
                    context.Fail("InvalidUserIdentifier");
                    return;
                }

                var user = await db.Users.AsNoTracking()
                    .Where(x => x.Id == userId)
                    .Select(x => new
                    {
                        x.IsActive,
                        Roles = x.UserRoles.Select(r => r.Role.Name).ToList()
                    })
                    .SingleOrDefaultAsync(context.HttpContext.RequestAborted);

                if (user == null || !user.IsActive)
                {
                    logger.LogWarning("JWT rejected for an unavailable account");
                    context.Fail("AccountUnavailable");
                    return;
                }

                var tokenRoles = context.Principal?.FindAll(ClaimTypes.Role)
                    .Select(x => x.Value)
                    .ToArray() ?? [];

                if (tokenRoles.Length == 0 || tokenRoles.Any(role => !user.Roles.Contains(role, StringComparer.Ordinal)))
                {
                    logger.LogWarning("JWT rejected because assigned roles have changed");
                    context.Fail("RoleChanged");
                }
            },
            OnAuthenticationFailed = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogWarning("JWT authentication failed. Path: {Path}, ExceptionType: {ExceptionType}",
                    context.Request.Path, context.Exception.GetType().Name);
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddHttpClient<
    IGoogleTranslateImportService,
    GoogleTranslateImportService>(client =>
    {
        client.BaseAddress = new Uri("https://translate.googleapis.com/");
        client.Timeout = TimeSpan.FromSeconds(30);
        client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
    })
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    AllowAutoRedirect = false,
    UseCookies = false
});

builder.Services.AddHttpClient<IRazorpayGateway, RazorpayGateway>(client =>
{
    client.BaseAddress = new Uri("https://api.razorpay.com/");
    client.Timeout = TimeSpan.FromSeconds(20);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    AllowAutoRedirect = false,
    UseCookies = false
});

builder.Services.AddOptions<RazorpayOptions>()
    .Bind(builder.Configuration.GetSection(RazorpayOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddHostedService<RazorpayWebhookRetryWorker>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
