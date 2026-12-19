using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Payments;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Services;

public sealed class PaymentConfirmationService : IPaymentConfirmationService
{
    private readonly ApplicationDbContext _db;
    private readonly IRazorpayGateway _gateway;
    private readonly RazorpayOptions _options;

    public PaymentConfirmationService(ApplicationDbContext db, IRazorpayGateway gateway, IOptions<RazorpayOptions> options)
    {
        _db = db;
        _gateway = gateway;
        _options = options.Value;
    }

    public async Task<bool> ConfirmAsync(long userId, string gatewayOrderId, string gatewayPaymentId, string signature, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(gatewayOrderId) || string.IsNullOrWhiteSpace(gatewayPaymentId))
            return false;

        var validSignature = RazorpaySignatureVerifier.VerifyPayment(
            gatewayOrderId, gatewayPaymentId, signature, _options.KeySecret);

        if (!validSignature)
            return false;

        var gatewayPayment = await _gateway.GetPaymentAsync(gatewayPaymentId, ct);

        if (gatewayPayment.Status != "captured" ||
           gatewayPayment.OrderId != gatewayOrderId ||
           gatewayPayment.Id != gatewayPaymentId)
            return false;

        await using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);

        var payment = await _db.Payments
            .Include(x => x.Order)
            .ThenInclude(x => x.OrderItems)
            .FirstOrDefaultAsync(x =>
                x.ProviderReference == gatewayOrderId &&
                x.Order.UserId == userId &&
                !x.IsDeleted, ct);

        if (payment == null)
            return false;

        var expectedAmount = checked((long)decimal.Round(payment.Amount * 100, 0, MidpointRounding.AwayFromZero));

        if (gatewayPayment.Amount != expectedAmount ||
           gatewayPayment.Currency != payment.Currency ||
           payment.Currency != _options.Currency)
            return false;

        if (payment.Status == "Captured")
            return payment.GatewayPaymentId == gatewayPaymentId;

        if (payment.Status != "Created" || payment.Order.Status != "PendingPayment")
            return false;

        foreach (var item in payment.Order.OrderItems)
        {
            if (item.Quantity <= 0)
                return false;

            var updated = await _db.Inventories
                .Where(x => x.ProductId == item.ProductId &&
                    !x.IsDeleted &&
                    x.QuantityAvailable >= item.Quantity)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.QuantityAvailable, x => x.QuantityAvailable - item.Quantity), ct);

            if (updated != 1)
            {
                await transaction.RollbackAsync(ct);
                return false;
            }
        }

        payment.Status = "Captured";
        payment.GatewayPaymentId = gatewayPaymentId;
        payment.VerifiedAtUtc = DateTime.UtcNow;
        payment.Order.Status = "Pending";
        payment.Order.StatusUpdatedAtUtc = DateTime.UtcNow;

        var cart = await _db.Carts
            .Include(x => x.CartItems)
            .FirstOrDefaultAsync(x => x.UserId == userId, ct);

        if (cart != null)
        {
            foreach (var orderItem in payment.Order.OrderItems)
            {
                var cartItem = cart.CartItems.FirstOrDefault(x => x.ProductId == orderItem.ProductId);

                if (cartItem != null)
                {
                    if (cartItem.Quantity == orderItem.Quantity)
                        _db.CartItems.Remove(cartItem);
                    else if (cartItem.Quantity > orderItem.Quantity)
                        cartItem.Quantity -= orderItem.Quantity;
                }
            }
        }

        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return true;
    }
}