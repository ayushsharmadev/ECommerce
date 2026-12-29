using ECommerce.Infrastructure.Services;

namespace ECommerce.Api.BackgroundServices;

public sealed class RazorpayWebhookRetryWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RazorpayWebhookRetryWorker> _logger;

    public RazorpayWebhookRetryWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<RazorpayWebhookRetryWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<RazorpayWebhookProcessingService>();
                await processor.ProcessPendingAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Razorpay webhook retry worker failed");
            }
        }
    }
}