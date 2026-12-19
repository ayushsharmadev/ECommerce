namespace ECommerce.Application.Interfaces;

public interface IPaymentConfirmationService
{
    Task<bool> ConfirmAsync(long userId, string gatewayOrderId, string gatewayPaymentId, string signature, CancellationToken ct = default);
}
