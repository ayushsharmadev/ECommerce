using ECommerce.Application.DTOs.Payments;

namespace ECommerce.Application.Interfaces;

public interface IPendingCheckoutService
{
    Task<PaymentCheckoutDto> StartAsync(long userId, long addressId, CancellationToken ct = default);
}
