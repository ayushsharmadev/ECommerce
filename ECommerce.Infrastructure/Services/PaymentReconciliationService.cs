using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.Services;

public sealed class PaymentReconciliationService : IPaymentReconciliationService
{
    private readonly ApplicationDbContext _db;
    private readonly IRazorpayGateway _gateway;
    private readonly PaymentSettlementService _settlement;
    private readonly ILogger<PaymentReconciliationService> _logger;

    public PaymentReconciliationService(
        ApplicationDbContext db,
        IRazorpayGateway gateway,
        PaymentSettlementService settlement,
        ILogger<PaymentReconciliationService> logger)
    {
        _db = db;
        _gateway = gateway;
        _settlement = settlement;
        _logger = logger;
    }

    public async Task<int> ReconcilePendingAsync(CancellationToken ct = default)
    {
        var payments = await _db.Payments.AsNoTracking()
            .Where(x => !x.IsDeleted &&
                (x.Status == "Created" ||
                 x.Status == "Initializing" ||
                 x.Status == "InitializationUnknown"))
            .OrderBy(x => x.CreatedAtUtc)
            .ThenBy(x => x.Id)
            .Take(100)
            .Select(x => new
            {
                x.Id,
                x.OrderId,
                x.ProviderReference,
                x.Status,
                x.Amount,
                x.Currency
            })
            .ToListAsync(ct);

        var requiresAttention = 0;

        foreach (var payment in payments)
        {
            ct.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(payment.ProviderReference) ||
                !payment.ProviderReference.StartsWith("order_", StringComparison.Ordinal))
            {
                _logger.LogWarning(
                    "Payment {PaymentId} requires gateway-order reconciliation. Status: {Status}",
                    payment.Id, payment.Status);
                requiresAttention++;
                continue;
            }

            var gatewayOrder = await _gateway.GetOrderAsync(payment.ProviderReference, ct);

            if (gatewayOrder == null)
            {
                _logger.LogWarning("Gateway order unavailable for payment {PaymentId}", payment.Id);
                requiresAttention++;
                continue;
            }

            var expectedAmount = checked((long)decimal.Round(
                payment.Amount * 100, 0, MidpointRounding.AwayFromZero));

            if (gatewayOrder.Id != payment.ProviderReference ||
                gatewayOrder.Amount != expectedAmount ||
                gatewayOrder.Currency != payment.Currency)
            {
                _logger.LogError("Gateway order mismatch for payment {PaymentId}", payment.Id);
                requiresAttention++;
                continue;
            }

            var gatewayPayments = await _gateway.GetOrderPaymentsAsync(payment.ProviderReference, ct);

            var capturedPayments = gatewayPayments
                .Where(x => x.Status == "captured" &&
                    x.OrderId == payment.ProviderReference &&
                    x.Currency == payment.Currency &&
                    x.Amount == expectedAmount)
                .ToList();

            if (capturedPayments.Count != 1)
            {
                if (capturedPayments.Count > 1)
                {
                    _logger.LogError(
                        "Multiple captured gateway payments require review. PaymentId: {PaymentId}",
                        payment.Id);
                    requiresAttention++;
                }

                continue;
            }

            var result = await _settlement.SettleAsync(payment.Id, capturedPayments[0], ct);

            if (result is PaymentSettlementResult.Settled or PaymentSettlementResult.AlreadySettled)
            {
                _logger.LogInformation(
                    "Payment reconciled. PaymentId: {PaymentId}, OrderId: {OrderId}",
                    payment.Id, payment.OrderId);
            }
            else
            {
                _logger.LogWarning(
                    "Payment requires manual reconciliation. PaymentId: {PaymentId}, Result: {Result}",
                    payment.Id, result);
                requiresAttention++;
            }
        }

        return requiresAttention;
    }
}