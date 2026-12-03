using Microsoft.Extensions.Options;
using PaymentsWebhook.Application.Abstractions;
using PaymentsWebhook.Domain.Payments;
using PaymentsWebhook.Domain.Payments.Policies;

namespace PaymentsWebhook.Application.Payments.Process;

public sealed class PaymentEventQueueProcessor(
    IPendingPaymentEventQueue queue,
    IOrderRepository orders,
    IUnitOfWork unitOfWork,
    PaymentStatusPolicyRegistry policies,
    TimeProvider timeProvider,
    IOptions<PaymentQueueSettings> settings) : IPaymentEventQueueProcessor
{
    public async Task<int> ProcessPendingBatchAsync(CancellationToken cancellationToken)
    {
        var pendingKeys = await queue.GetPendingKeysAsync(settings.Value.BatchSize, cancellationToken);
        var processedCount = 0;
        foreach (var key in pendingKeys)
        {
            processedCount += await TryProcessAsync(key, cancellationToken) ? 1 : 0;
        }

        return processedCount;
    }

    private async Task<bool> TryProcessAsync(ProcessedEventKey key, CancellationToken cancellationToken)
    {
        try
        {
            return await ProcessAsync(key, cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            return false;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            await RecordFailureAsync(key, exception, cancellationToken);
            return false;
        }
        finally
        {
            unitOfWork.DiscardChanges();
        }
    }

    private async Task<bool> ProcessAsync(ProcessedEventKey key, CancellationToken cancellationToken)
    {
        var pendingEvent = await queue.FindPendingAsync(key, cancellationToken);
        if (pendingEvent is null)
        {
            return false;
        }

        var order = await orders.FindByIdAsync(pendingEvent.OrderId, cancellationToken)
            ?? throw new InvalidOperationException($"Order {pendingEvent.OrderId} does not exist.");
        policies.For(pendingEvent.PaymentStatus).ApplyTo(order, pendingEvent.Amount);
        pendingEvent.MarkProcessed(timeProvider.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task RecordFailureAsync(ProcessedEventKey key, Exception exception, CancellationToken cancellationToken)
    {
        unitOfWork.DiscardChanges();
        var pendingEvent = await queue.FindPendingAsync(key, cancellationToken);
        if (pendingEvent is null)
        {
            return;
        }

        pendingEvent.RegisterFailure(exception.Message, settings.Value.MaxAttempts);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
