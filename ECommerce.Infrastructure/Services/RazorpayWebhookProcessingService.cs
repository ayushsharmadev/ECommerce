using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.Services;

public sealed class RazorpayWebhookProcessingService
{
    private readonly ApplicationDbContext _db;
    private readonly IRazorpayGateway _gateway;
    private readonly PaymentSettlementService _settlement;
    private readonly ILogger<RazorpayWebhookProcessingService> _logger;

    public RazorpayWebhookProcessingService(
        ApplicationDbContext db,
        IRazorpayGateway gateway,
        PaymentSettlementService settlement,
        ILogger<RazorpayWebhookProcessingService> logger)
    {
        _db = db;
        _gateway = gateway;
        _settlement = settlement;
        _logger = logger;
    }

    public async Task<bool> ProcessAsync(long eventId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var leaseId = Guid.NewGuid();
        var leaseExpiry = now.AddMinutes(-5);

        var claimed = await _db.RazorpayWebhookEvents
            .Where(x => x.Id == eventId &&
                (x.Status == "Received" ||
                 (x.Status == "Failed" && (x.NextAttemptAtUtc == null || x.NextAttemptAtUtc <= now)) ||
                 (x.Status == "Processing" && x.ProcessingStartedAtUtc < leaseExpiry)))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, "Processing")
                .SetProperty(x => x.ProcessingLeaseId, leaseId)
                .SetProperty(x => x.ProcessingStartedAtUtc, now)
                .SetProperty(x => x.AttemptCount, x => x.AttemptCount + 1), ct);

        if (claimed != 1)
            return false;

        var webhookEvent = await _db.RazorpayWebhookEvents.AsNoTracking()
            .Where(x => x.Id == eventId)
            .Select(x => new { x.EventType, x.GatewayPaymentId, x.AttemptCount })
            .FirstAsync(ct);

        var processed = false;

        try
        {
            if (webhookEvent.EventType != "payment.captured")
            {
                processed = true;
            }
            else if (!string.IsNullOrWhiteSpace(webhookEvent.GatewayPaymentId))
            {
                var gatewayPayment = await _gateway.GetPaymentAsync(webhookEvent.GatewayPaymentId, ct);

                if (gatewayPayment.Status == "captured")
                {
                    var payment = await _db.Payments.AsNoTracking()
                        .Where(x => x.ProviderReference == gatewayPayment.OrderId && !x.IsDeleted)
                        .Select(x => new { x.Id })
                        .FirstOrDefaultAsync(ct);

                    if (payment != null)
                    {
                        var result = await _settlement.SettleAsync(payment.Id, gatewayPayment, ct);
                        processed = result is PaymentSettlementResult.Settled or PaymentSettlementResult.AlreadySettled;
                    }
                }
            }
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            _logger.LogError(ex, "Webhook processing failed. EventId: {EventId}", eventId);
        }

        if (processed)
        {
            var completed = await _db.RazorpayWebhookEvents
                .Where(x => x.Id == eventId &&
                    x.Status == "Processing" &&
                    x.ProcessingLeaseId == leaseId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, "Processed")
                    .SetProperty(x => x.ProcessedAtUtc, DateTime.UtcNow)
                    .SetProperty(x => x.ProcessingLeaseId, (Guid?)null)
                    .SetProperty(x => x.ProcessingStartedAtUtc, (DateTime?)null)
                    .SetProperty(x => x.LastErrorKey, (string?)null)
                    .SetProperty(x => x.NextAttemptAtUtc, (DateTime?)null), ct);

            return completed == 1;
        }

        var delayMinutes = Math.Min(60, Math.Pow(2, Math.Min(webhookEvent.AttemptCount, 6)));

        await _db.RazorpayWebhookEvents
            .Where(x => x.Id == eventId &&
                x.Status == "Processing" &&
                x.ProcessingLeaseId == leaseId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, "Failed")
                .SetProperty(x => x.ProcessingLeaseId, (Guid?)null)
                .SetProperty(x => x.ProcessingStartedAtUtc, (DateTime?)null)
                .SetProperty(x => x.LastErrorKey, "WebhookProcessingFailed")
                .SetProperty(x => x.NextAttemptAtUtc, DateTime.UtcNow.AddMinutes(delayMinutes)), ct);

        return false;
    }

    public async Task<int> ProcessPendingAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var leaseExpiry = now.AddMinutes(-5);

        var ids = await _db.RazorpayWebhookEvents.AsNoTracking()
            .Where(x => x.Status == "Received" ||
                (x.Status == "Failed" && (x.NextAttemptAtUtc == null || x.NextAttemptAtUtc <= now)) ||
                (x.Status == "Processing" && x.ProcessingStartedAtUtc < leaseExpiry))
            .OrderBy(x => x.CreatedAtUtc)
            .Take(50)
            .Select(x => x.Id)
            .ToListAsync(ct);

        var processed = 0;

        foreach (var id in ids)
        {
            if (await ProcessAsync(id, ct))
                processed++;
        }

        return processed;
    }
}