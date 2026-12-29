using ECommerce.Application.DTOs.Payments;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public sealed class OrderPaymentQueryService : IOrderPaymentQueryService
{
    private readonly ApplicationDbContext _db;

    public OrderPaymentQueryService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<OrderPaymentStatusDto?> GetStatusAsync(long userId, long orderId, CancellationToken ct = default)
    {
        if (userId <= 0 || orderId <= 0)
            return null;

        var order = await _db.Orders.AsNoTracking()
            .Where(x => x.Id == orderId && x.UserId == userId && !x.IsDeleted)
            .Select(x => new { x.Id, x.Status, x.TotalAmount })
            .FirstOrDefaultAsync(ct);

        if (order == null)
            return null;

        var payment = await _db.Payments.AsNoTracking()
            .Where(x => x.OrderId == orderId && !x.IsDeleted)
            .OrderByDescending(x => x.VerifiedAtUtc.HasValue)
            .ThenByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new
            {
                x.Id,
                x.Status,
                x.GatewayPaymentId,
                x.Amount,
                x.Currency,
                x.VerifiedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        return new OrderPaymentStatusDto
        {
            OrderId = order.Id,
            PaymentId = payment?.Id,
            OrderStatus = order.Status,
            PaymentStatus = payment?.Status ?? "NotStarted",
            GatewayPaymentId = payment?.GatewayPaymentId,
            Amount = payment?.Amount ?? order.TotalAmount,
            Currency = payment?.Currency ?? "INR",
            PaidAtUtc = payment?.VerifiedAtUtc,
            IsPaid = payment?.Status == "Captured" &&
                payment.VerifiedAtUtc.HasValue &&
                order.Status != "PendingPayment"
        };
    }
}