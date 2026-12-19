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

    public Task<PaymentDto> CreatePaymentAsync(CreatePaymentDto dto)
    {
        throw new NotSupportedException("Legacy payment creation is disabled. Use verified gateway payments.");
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