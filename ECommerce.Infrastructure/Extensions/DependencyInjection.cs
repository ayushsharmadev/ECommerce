using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ECommerce.Application.Interfaces;

namespace ECommerce.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>(); 
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IUserAddressService, UserAddressService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<ITranslationService, TranslationService>();
        services.AddScoped<ILanguageKeyService, LanguageKeyService>();
        services.AddScoped<ILanguageService, LanguageService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IAdminLanguageService, AdminLanguageService>();
        services.AddScoped<IGoogleTranslateImportService, GoogleTranslateImportService>();
        services.AddScoped<IPendingCheckoutService, PendingCheckoutService>();
        services.AddScoped<IPaymentConfirmationService, PaymentConfirmationService>();
        services.AddScoped<IOrderPaymentQueryService, OrderPaymentQueryService>();
        services.AddScoped<IPaymentReconciliationService, PaymentReconciliationService>();
        services.AddScoped<PaymentSettlementService>();
        services.AddScoped<InventoryReservationReleaseService>();
        services.AddScoped<RazorpayWebhookProcessingService>();
        services.AddScoped<RazorpayWebhookProcessingService>();
        var redisConnection = configuration["Redis:ConnectionString"];

        if (!string.IsNullOrWhiteSpace(redisConnection))
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnection;
            });
        }
        else
        {
            services.AddDistributedMemoryCache();
        }

        return services;
    }
}
