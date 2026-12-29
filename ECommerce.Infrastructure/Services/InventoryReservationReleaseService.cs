using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ECommerce.Infrastructure.Services;

public sealed class InventoryReservationReleaseService
{
    private readonly ApplicationDbContext _db;

    public InventoryReservationReleaseService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<bool> ReleaseAsync(long orderId, CancellationToken ct = default)
    {
        if (orderId <= 0)
            return false;

        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

        var payment = await _db.Payments.AsNoTracking()
            .Where(x => x.OrderId == orderId && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new { x.Status, x.GatewayPaymentId })
            .FirstOrDefaultAsync(ct);

        if (payment == null || payment.Status != "Failed" || payment.GatewayPaymentId != null)
            return false;

        var reservations = await _db.InventoryReservations
            .Where(x => x.OrderId == orderId && x.Status == "Reserved")
            .OrderBy(x => x.ProductId)
            .ToListAsync(ct);

        if (reservations.Count == 0)
            return false;

        foreach (var reservation in reservations)
        {
            var updated = await _db.Inventories
                .Where(x => x.ProductId == reservation.ProductId &&
                    !x.IsDeleted &&
                    x.ReservedQuantity >= reservation.Quantity)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.QuantityAvailable,
                        x => x.QuantityAvailable + reservation.Quantity)
                    .SetProperty(x => x.ReservedQuantity,
                        x => x.ReservedQuantity - reservation.Quantity), ct);

            if (updated != 1)
            {
                await transaction.RollbackAsync(ct);
                return false;
            }

            reservation.Status = "Released";
            reservation.ReleasedAtUtc = DateTime.UtcNow;
            reservation.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return true;
    }
}