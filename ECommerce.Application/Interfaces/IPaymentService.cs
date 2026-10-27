using ECommerce.Application.DTOs.Payments;

namespace ECommerce.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentDto> CreatePaymentAsync(
        CreatePaymentDto dto);

    Task<List<PaymentDto>> GetPaymentsAsync();
}