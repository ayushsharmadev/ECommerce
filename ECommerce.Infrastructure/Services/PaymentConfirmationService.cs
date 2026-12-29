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
    private readonly PaymentSettlementService _settlement;
    private readonly RazorpayOptions _options;

    public PaymentConfirmationService(
        ApplicationDbContext db,
        IRazorpayGateway gateway,
        PaymentSettlementService settlement,
        IOptions<RazorpayOptions> options)
    {
        _db = db;
        _gateway = gateway;
        _settlement = settlement;
        _options = options.Value;
    }

    public async Task<bool> ConfirmAsync(
        long userId, string gatewayOrderId, string gatewayPaymentId,
        string signature, CancellationToken ct = default)
    {
        if (userId <= 0 || string.IsNullOrWhiteSpace(gatewayOrderId) ||
            string.IsNullOrWhiteSpace(gatewayPaymentId) ||
            string.IsNullOrWhiteSpace(signature))
            return false;

        if (!RazorpaySignatureVerifier.VerifyPayment(
            gatewayOrderId, gatewayPaymentId, signature, _options.KeySecret))
            return false;

        var payment = await _db.Payments.AsNoTracking()
            .Where(x => x.ProviderReference == gatewayOrderId &&
                x.Order.UserId == userId && !x.IsDeleted)
            .Select(x => new { x.Id })
            .FirstOrDefaultAsync(ct);

        if (payment == null)
            return false;

        var gatewayPayment = await _gateway.GetPaymentAsync(gatewayPaymentId, ct);

        if (gatewayPayment.Status != "captured" ||
            gatewayPayment.Id != gatewayPaymentId ||
            gatewayPayment.OrderId != gatewayOrderId)
            return false;

        var result = await _settlement.SettleAsync(payment.Id, gatewayPayment, ct);

        return result is PaymentSettlementResult.Settled or PaymentSettlementResult.AlreadySettled;
    }
}