using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ECommerce.Infrastructure.Services;

public enum PaymentSettlementResult
{
    Settled,
    AlreadySettled,
    NotFound,
    InvalidPayment,
    RequiresReconciliation
}

public sealed class PaymentSettlementService
{
    private readonly ApplicationDbContext _db;

    public PaymentSettlementService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PaymentSettlementResult> SettleAsync(
        long paymentId, GatewayPaymentInfo gatewayPayment, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(gatewayPayment);

        if (paymentId <= 0 || gatewayPayment.Status != "captured" ||
            string.IsNullOrWhiteSpace(gatewayPayment.Id) ||
            string.IsNullOrWhiteSpace(gatewayPayment.OrderId))
            return PaymentSettlementResult.InvalidPayment;

        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

        var payment = await _db.Payments
            .Include(x => x.Order)
            .ThenInclude(x => x.OrderItems)
            .FirstOrDefaultAsync(x => x.Id == paymentId && !x.IsDeleted, ct);

        if (payment == null)
            return PaymentSettlementResult.NotFound;

        var expectedAmount = checked((long)decimal.Round(
            payment.Amount * 100, 0, MidpointRounding.AwayFromZero));

        if (payment.ProviderReference != gatewayPayment.OrderId ||
            payment.Currency != gatewayPayment.Currency ||
            payment.Amount != payment.Order.TotalAmount ||
            gatewayPayment.Amount != expectedAmount)
            return PaymentSettlementResult.InvalidPayment;

        if (payment.Status == "Captured")
        {
            if (payment.GatewayPaymentId != gatewayPayment.Id ||
                payment.Order.Status == "PendingPayment")
                return PaymentSettlementResult.RequiresReconciliation;

            var reservationCount = await _db.InventoryReservations.AsNoTracking()
                .CountAsync(x => x.OrderId == payment.OrderId, ct);

            var consumedCount = await _db.InventoryReservations.AsNoTracking()
                .CountAsync(x => x.OrderId == payment.OrderId && x.Status == "Consumed", ct);

            return reservationCount > 0 && reservationCount == consumedCount
                ? PaymentSettlementResult.AlreadySettled
                : PaymentSettlementResult.RequiresReconciliation;
        }

        if (payment.Status != "Created" || payment.Order.Status != "PendingPayment")
            return PaymentSettlementResult.RequiresReconciliation;

        var items = payment.Order.OrderItems.OrderBy(x => x.ProductId).ToList();

        if (items.Count == 0 || items.Any(x => x.Quantity <= 0))
            return PaymentSettlementResult.RequiresReconciliation;

        var reservations = await _db.InventoryReservations
            .Where(x => x.OrderId == payment.OrderId)
            .OrderBy(x => x.ProductId)
            .ToListAsync(ct);

        if (reservations.Count != items.Count)
            return PaymentSettlementResult.RequiresReconciliation;

        foreach (var item in items)
        {
            var reservation = reservations.FirstOrDefault(x =>
                x.ProductId == item.ProductId &&
                x.Quantity == item.Quantity &&
                x.Status == "Reserved");

            if (reservation == null)
                return PaymentSettlementResult.RequiresReconciliation;
        }

        foreach (var item in items)
        {
            var updated = await _db.Inventories
                .Where(x => x.ProductId == item.ProductId &&
                    !x.IsDeleted &&
                    x.ReservedQuantity >= item.Quantity)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.ReservedQuantity,
                        x => x.ReservedQuantity - item.Quantity), ct);

            if (updated != 1)
            {
                await transaction.RollbackAsync(ct);
                return PaymentSettlementResult.RequiresReconciliation;
            }
        }

        var now = DateTime.UtcNow;

        foreach (var reservation in reservations)
        {
            reservation.Status = "Consumed";
            reservation.ConsumedAtUtc = now;
            reservation.UpdatedAtUtc = now;
        }

        payment.Status = "Captured";
        payment.GatewayPaymentId = gatewayPayment.Id;
        payment.VerifiedAtUtc = now;
        payment.UpdatedAtUtc = now;

        payment.Order.Status = "Pending";
        payment.Order.StatusUpdatedAtUtc = now;
        payment.Order.UpdatedAtUtc = now;

        var cart = await _db.Carts
            .Include(x => x.CartItems)
            .FirstOrDefaultAsync(x => x.UserId == payment.Order.UserId, ct);

        if (cart != null)
        {
            foreach (var item in items)
            {
                var cartItem = cart.CartItems.FirstOrDefault(x => x.ProductId == item.ProductId);

                if (cartItem == null)
                    continue;

                if (cartItem.Quantity == item.Quantity)
                    _db.CartItems.Remove(cartItem);
                else if (cartItem.Quantity > item.Quantity)
                    cartItem.Quantity -= item.Quantity;
            }
        }

        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return PaymentSettlementResult.Settled;
    }
}