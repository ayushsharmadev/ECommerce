namespace ECommerce.Application.Interfaces;

public interface IPaymentReconciliationService
{
    Task<int> ReconcilePendingAsync(CancellationToken ct = default);
}