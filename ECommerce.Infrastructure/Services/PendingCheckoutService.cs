using ECommerce.Application.DTOs.Payments;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Payments;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Services;

public sealed class PendingCheckoutService : IPendingCheckoutService
{
    private readonly ApplicationDbContext _db;
    private readonly IRazorpayGateway _gateway;
    private readonly RazorpayOptions _options;

    public PendingCheckoutService(ApplicationDbContext db, IRazorpayGateway gateway, IOptions<RazorpayOptions> options)
    {
        _db = db;
        _gateway = gateway;
        _options = options.Value;
    }

    public async Task<PaymentCheckoutDto> StartAsync(long userId, long addressId, CancellationToken ct = default)
    {
        var addressExists = await _db.UserAddresses.AsNoTracking()
            .AnyAsync(x => x.Id == addressId && x.UserId == userId && !x.IsDeleted, ct);

        if (!addressExists)
            throw new InvalidOperationException("InvalidDeliveryAddress");

        var cart = await _db.Carts.AsNoTracking()
            .Include(x => x.CartItems)
            .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.UserId == userId && !x.IsDeleted, ct);

        if (cart == null || cart.CartItems.Count == 0)
            throw new InvalidOperationException("CartEmpty");

        decimal total = 0;

        foreach (var item in cart.CartItems)
        {
            if (item.Quantity <= 0 || item.Product.IsDeleted || !item.Product.IsActive)
                throw new InvalidOperationException("InvalidCartItem");

            var available = await _db.Inventories.AsNoTracking()
                .Where(x => x.ProductId == item.ProductId && !x.IsDeleted)
                .Select(x => (int?)x.QuantityAvailable)
                .FirstOrDefaultAsync(ct);

            if (available == null || available.Value < item.Quantity)
                throw new InvalidOperationException("InsufficientStock");

            total += item.Product.Price * item.Quantity;
        }

        if (total <= 0)
            throw new InvalidOperationException("InvalidPaymentAmount");

        var amountMinor = checked((long)decimal.Round(total * 100, 0, MidpointRounding.AwayFromZero));
        var receipt = $"ec_{Guid.NewGuid():N}";

        var order = new Order
        {
            UserId = userId,
            ShippingAddressId = addressId,
            TotalAmount = total,
            Status = "PendingPayment",
            CreatedAtUtc = DateTime.UtcNow
        };

        foreach (var item in cart.CartItems)
        {
            order.OrderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.Product.Price,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);

        var payment = new Payment
        {
            OrderId = order.Id,
            Amount = total,
            Currency = _options.Currency,
            Status = "Initializing",
            ProviderReference = receipt,
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync(ct);

        try
        {
            var gatewayOrderId = await _gateway.CreateOrderAsync(amountMinor, _options.Currency, receipt, ct);
            payment.ProviderReference = gatewayOrderId;
            payment.Status = "Created";
            await _db.SaveChangesAsync(ct);

            return new PaymentCheckoutDto
            {
                OrderId = order.Id,
                GatewayOrderId = gatewayOrderId,
                KeyId = _options.KeyId,
                AmountMinor = amountMinor,
                Currency = _options.Currency
            };
        }
        catch
        {
            payment.Status = "InitializationFailed";
            await _db.SaveChangesAsync(CancellationToken.None);
            throw;
        }
    }
}