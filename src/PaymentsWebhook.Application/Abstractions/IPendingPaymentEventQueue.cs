using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.Application.Abstractions;

public interface IPendingPaymentEventQueue
{
    Task<IReadOnlyList<ProcessedEventKey>> GetPendingKeysAsync(int batchSize, CancellationToken cancellationToken);

    Task<ProcessedEvent?> FindPendingAsync(ProcessedEventKey key, CancellationToken cancellationToken);
}
