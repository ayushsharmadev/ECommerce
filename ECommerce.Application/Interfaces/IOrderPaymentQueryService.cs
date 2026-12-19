using ECommerce.Application.DTOs.Payments;

namespace ECommerce.Application.Interfaces;

public interface IOrderPaymentQueryService
{
    Task<OrderPaymentStatusDto?> GetStatusAsync(long userId, long orderId, CancellationToken ct = default);
}