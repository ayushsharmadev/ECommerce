using ECommerce.Application.DTOs.Payments;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(
        IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreatePaymentDto dto)
    {
        var payment =
            await _paymentService
                .CreatePaymentAsync(dto);

        return Ok(payment);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var payments =
            await _paymentService
                .GetPaymentsAsync();

        return Ok(payments);
    }
}