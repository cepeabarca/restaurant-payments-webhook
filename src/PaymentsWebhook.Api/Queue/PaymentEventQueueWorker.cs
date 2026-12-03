using Microsoft.Extensions.Options;
using PaymentsWebhook.Application.Payments.Process;

namespace PaymentsWebhook.Api.Queue;

public sealed partial class PaymentEventQueueWorker(
    IServiceScopeFactory scopeFactory,
    PaymentEventQueueSignal signal,
    IOptions<PaymentQueueSettings> settings,
    ILogger<PaymentEventQueueWorker> logger) : BackgroundService
{
    private TimeSpan PollingInterval => TimeSpan.FromMilliseconds(settings.Value.PollingIntervalInMilliseconds);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var processedCount = await DrainBatchAsync(stoppingToken);
            if (processedCount == 0)
            {
                await signal.WaitForEventOrTimeoutAsync(PollingInterval, stoppingToken);
            }
        }
    }

    private async Task<int> DrainBatchAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var processor = scope.ServiceProvider.GetRequiredService<IPaymentEventQueueProcessor>();
            var processedCount = await processor.ProcessPendingBatchAsync(stoppingToken);
            LogBatchProcessed(processedCount);
            return processedCount;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogBatchFailed(exception);
            return 0;
        }
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "Processed {ProcessedCount} payment events from the queue.")]
    private partial void LogBatchProcessed(int processedCount);

    [LoggerMessage(Level = LogLevel.Error, Message = "Payment event queue batch failed; retrying on the next poll.")]
    private partial void LogBatchFailed(Exception exception);
}
