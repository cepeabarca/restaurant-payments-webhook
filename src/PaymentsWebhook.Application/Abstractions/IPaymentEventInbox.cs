using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.Application.Abstractions;

public interface IPaymentEventInbox
{
    Task<ProcessedEvent?> FindAsync(ProcessedEventKey key, CancellationToken cancellationToken);

    void Add(ProcessedEvent processedEvent);
}
