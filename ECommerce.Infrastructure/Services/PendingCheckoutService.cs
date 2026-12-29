using ECommerce.Application.DTOs.Payments;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Payments;
using ECommerce.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Data;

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

    public async Task<CheckoutStartResultDto> StartAsync(long userId, long addressId, Guid checkoutAttemptId, CancellationToken ct = default)
    {
        if (userId <= 0 || addressId <= 0 || checkoutAttemptId == Guid.Empty)
            throw new InvalidOperationException("InvalidCheckoutRequest");

        var existing = await FindExistingAttemptAsync(userId, addressId, checkoutAttemptId, ct);
        if (existing != null)
            return existing;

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
        var now = DateTime.UtcNow;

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
            CreatedAtUtc = now
        };

        foreach (var item in cart.CartItems)
        {
            order.OrderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.Product.Price,
                CreatedAtUtc = now
            });
        }

        var payment = new Payment
        {
            Order = order,
            CheckoutAttemptId = checkoutAttemptId,
            Amount = total,
            Currency = _options.Currency,
            Status = "Initializing",
            ProviderReference = receipt,
            CreatedAtUtc = now
        };

        await using (var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct))
        {
            try
            {
                foreach (var item in cart.CartItems.OrderBy(x => x.ProductId))
                {
                    var updated = await _db.Inventories
                        .Where(x => x.ProductId == item.ProductId &&
                            !x.IsDeleted &&
                            x.QuantityAvailable >= item.Quantity)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(x => x.QuantityAvailable, x => x.QuantityAvailable - item.Quantity)
                            .SetProperty(x => x.ReservedQuantity, x => x.ReservedQuantity + item.Quantity), ct);

                    if (updated != 1)
                        throw new InvalidOperationException("InsufficientStock");

                    _db.InventoryReservations.Add(new InventoryReservation
                    {
                        Order = order,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Status = "Reserved",
                        ExpiresAtUtc = now.AddMinutes(15),
                        CreatedAtUtc = now
                    });
                }

                _db.Payments.Add(payment);
                await _db.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                await transaction.RollbackAsync(ct);
                _db.ChangeTracker.Clear();

                var concurrent = await FindExistingAttemptAsync(userId, addressId, checkoutAttemptId, ct);
                if (concurrent != null)
                    return concurrent;

                throw new InvalidOperationException("CheckoutInitializationPending");
            }
        }

        string gatewayOrderId;

        try
        {
            gatewayOrderId = await _gateway.CreateOrderAsync(amountMinor, _options.Currency, receipt, ct);
        }
        catch (HttpRequestException)
        {
            payment.Status = "InitializationUnknown";
            await _db.SaveChangesAsync(CancellationToken.None);
            return new CheckoutStartResultDto
            {
                Status = "Unknown",
                OrderId = payment.OrderId,
                ErrorKey = "CheckoutInitializationUnknown"
            };
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            payment.Status = "InitializationUnknown";
            await _db.SaveChangesAsync(CancellationToken.None);
            return new CheckoutStartResultDto
            {
                Status = "Unknown",
                OrderId = payment.OrderId,
                ErrorKey = "CheckoutInitializationUnknown"
            };
        }

        payment.ProviderReference = gatewayOrderId;
        payment.Status = "Created";
        await _db.SaveChangesAsync(ct);

        return new CheckoutStartResultDto
        {
            Status = "Ready",
            OrderId = payment.OrderId,
            Checkout = BuildCheckout(payment.OrderId, gatewayOrderId, amountMinor)
        };
    }

    private async Task<CheckoutStartResultDto?> FindExistingAttemptAsync(long userId, long addressId, Guid attemptId, CancellationToken ct)
    {
        var existing = await _db.Payments.AsNoTracking()
            .Where(x => x.CheckoutAttemptId == attemptId && !x.IsDeleted)
            .Select(x => new
            {
                x.OrderId,
                x.Status,
                x.ProviderReference,
                x.Amount,
                x.Currency,
                OrderStatus = x.Order.Status,
                UserId = x.Order.UserId,
                AddressId = x.Order.ShippingAddressId
            })
            .FirstOrDefaultAsync(ct);

        if (existing == null)
            return null;

        if (existing.UserId != userId || existing.AddressId != addressId)
            throw new InvalidOperationException("InvalidCheckoutRequest");

        if (existing.Status == "Captured" && existing.OrderStatus != "PendingPayment")
        {
            return new CheckoutStartResultDto
            {
                Status = "AlreadyPaid",
                OrderId = existing.OrderId
            };
        }

        if (existing.Status == "Created")
        {
            var amountMinor = checked((long)decimal.Round(existing.Amount * 100, 0, MidpointRounding.AwayFromZero));

            return new CheckoutStartResultDto
            {
                Status = "Ready",
                OrderId = existing.OrderId,
                Checkout = BuildCheckout(existing.OrderId, existing.ProviderReference, amountMinor, existing.Currency)
            };
        }

        return new CheckoutStartResultDto
        {
            Status = existing.Status == "InitializationUnknown" ? "Unknown" : "Pending",
            OrderId = existing.OrderId,
            ErrorKey = existing.Status == "InitializationUnknown"
                ? "CheckoutInitializationUnknown"
                : "CheckoutInitializationPending"
        };
    }

    private PaymentCheckoutDto BuildCheckout(long orderId, string gatewayOrderId, long amountMinor, string? currency = null)
    {
        return new PaymentCheckoutDto
        {
            OrderId = orderId,
            GatewayOrderId = gatewayOrderId,
            KeyId = _options.KeyId,
            AmountMinor = amountMinor,
            Currency = currency ?? _options.Currency
        };
    }

    private static bool IsUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException sql && (sql.Number == 2601 || sql.Number == 2627);
    }
}