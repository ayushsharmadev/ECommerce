using ECommerce.Application.DTOs.Payments;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly ApplicationDbContext _context;

    public PaymentService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaymentDto> CreatePaymentAsync(
        CreatePaymentDto dto)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(x =>
                x.Id == dto.OrderId);

        if (order == null)
        {
            throw new Exception("Order not found.");
        }

        var payment = new Payment
        {
            OrderId = dto.OrderId,
            Amount = dto.Amount,
            Status = "Paid",
            ProviderReference =
                Guid.NewGuid().ToString(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Payments.Add(payment);

        await _context.SaveChangesAsync();

        return new PaymentDto
        {
            Id = payment.Id,
            OrderId = payment.OrderId,
            Amount = payment.Amount,
            Status = payment.Status
        };
    }

    public async Task<List<PaymentDto>> GetPaymentsAsync()
    {
        return await _context.Payments
            .Select(x => new PaymentDto
            {
                Id = x.Id,
                OrderId = x.OrderId,
                Amount = x.Amount,
                Status = x.Status
            })
            .ToListAsync();
    }
}