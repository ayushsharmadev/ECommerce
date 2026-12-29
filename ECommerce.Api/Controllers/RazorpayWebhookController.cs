using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Payments;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace ECommerce.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/webhooks/razorpay")]
public sealed class RazorpayWebhookController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly RazorpayOptions _options;
    private readonly RazorpayWebhookProcessingService _processor;

    public RazorpayWebhookController(
        ApplicationDbContext db,
        IOptions<RazorpayOptions> options,
        RazorpayWebhookProcessingService processor)
    {
        _db = db;
        _options = options.Value;
        _processor = processor;
    }

    [HttpPost]
    [RequestSizeLimit(262144)]
    public async Task<IActionResult> Receive(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_options.WebhookSecret))
            return StatusCode(StatusCodes.Status503ServiceUnavailable);

        using var stream = new MemoryStream();
        await Request.Body.CopyToAsync(stream, ct);
        var body = stream.ToArray();

        var signature = Request.Headers["X-Razorpay-Signature"].ToString();

        if (!RazorpaySignatureVerifier.VerifyWebhook(body, signature, _options.WebhookSecret))
            return Unauthorized();

        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;

        if (!root.TryGetProperty("event", out var eventTypeElement) ||
            eventTypeElement.ValueKind != JsonValueKind.String)
            return BadRequest();

        var eventType = eventTypeElement.GetString() ?? string.Empty;
        var eventId = Request.Headers["X-Razorpay-Event-Id"].ToString();

        if (string.IsNullOrWhiteSpace(eventId))
            return BadRequest();

        string? gatewayPaymentId = null;

        if (eventType == "payment.captured")
        {
            if (!root.TryGetProperty("payload", out var payload) ||
                !payload.TryGetProperty("payment", out var paymentElement) ||
                !paymentElement.TryGetProperty("entity", out var entity) ||
                !entity.TryGetProperty("id", out var paymentIdElement))
                return BadRequest();

            gatewayPaymentId = paymentIdElement.GetString();

            if (string.IsNullOrWhiteSpace(gatewayPaymentId))
                return BadRequest();
        }

        var existing = await _db.RazorpayWebhookEvents.AsNoTracking()
            .Where(x => x.EventId == eventId)
            .Select(x => new { x.Id, x.Status })
            .FirstOrDefaultAsync(ct);

        if (existing?.Status == "Processed")
            return Ok();

        if (existing == null)
        {
            var webhookEvent = new RazorpayWebhookEvent
            {
                EventId = eventId,
                EventType = eventType,
                GatewayPaymentId = gatewayPaymentId,
                Status = "Received",
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.RazorpayWebhookEvents.Add(webhookEvent);

            try
            {
                await _db.SaveChangesAsync(ct);
                existing = new { webhookEvent.Id, webhookEvent.Status };
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is SqlException sql &&
                (sql.Number == 2601 || sql.Number == 2627))
            {
                _db.Entry(webhookEvent).State = EntityState.Detached;
                existing = await _db.RazorpayWebhookEvents.AsNoTracking()
                    .Where(x => x.EventId == eventId)
                    .Select(x => new { x.Id, x.Status })
                    .FirstOrDefaultAsync(ct);
            }
        }

        if (existing == null)
            return StatusCode(StatusCodes.Status503ServiceUnavailable);

        if (existing.Status == "Processed")
            return Ok();

        await _processor.ProcessAsync(existing.Id, ct);

        return Ok();
    }
}