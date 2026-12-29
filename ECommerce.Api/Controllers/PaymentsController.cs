using ECommerce.Application.DTOs.Payments;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly IPendingCheckoutService _checkout;
    private readonly IPaymentConfirmationService _confirmation;
    private readonly IOrderPaymentQueryService _paymentQuery;

    public PaymentsController(IPaymentService paymentService, IPendingCheckoutService checkout, IPaymentConfirmationService confirmation, IOrderPaymentQueryService paymentQuery)
    {
        _paymentService = paymentService;
        _checkout = checkout;
        _confirmation = confirmation;
        _paymentQuery = paymentQuery;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _paymentService.GetPaymentsAsync());
    }

    [HttpPost]
    public IActionResult Create()
    {
        return StatusCode(StatusCodes.Status410Gone);
    }

    [HttpPost("start")]
    public async Task<IActionResult> StartPayment([FromBody] StartGatewayPaymentDto dto, CancellationToken ct)
    {
        if (!long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) || userId <= 0)
            return Unauthorized();

        var result = await _checkout.StartAsync(userId, dto.AddressId, dto.CheckoutAttemptId, ct);

        return result.Status switch
        {
            "Ready" => Ok(result),
            "AlreadyPaid" => Ok(result),
            "Pending" => Accepted(result),
            "Unknown" => Accepted(result),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                new { ErrorKey = "UnexpectedCheckoutState" })
        };
    }

    [HttpPost("verify")]
    public async Task<IActionResult> Verify([FromBody] VerifyGatewayPaymentDto dto, CancellationToken ct)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(value, out var userId))
            return Unauthorized();

        var success = await _confirmation.ConfirmAsync(
            userId,
            dto.GatewayOrderId,
            dto.GatewayPaymentId,
            dto.Signature,
            ct);

        if (!success)
            return BadRequest(new { ErrorKey = "PaymentVerificationFailed" });

        return Ok(new { Success = true });
    }

    [HttpGet("orders/{orderId:long}/status")]
    public async Task<IActionResult> GetPaymentStatus(long orderId, CancellationToken ct)
    {
        if (!long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        var result = await _paymentQuery.GetStatusAsync(userId, orderId, ct);
        if (result == null)
            return NotFound();

        return Ok(result);
    }
}