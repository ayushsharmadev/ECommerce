using ECommerce.Application.DTOs.Payments;

namespace ECommerce.Application.Interfaces;

public interface IPendingCheckoutService
{
    Task<CheckoutStartResultDto> StartAsync(long userId, long addressId, Guid checkoutAttemptId, CancellationToken ct = default);
}