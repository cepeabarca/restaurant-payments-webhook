using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.Application.Payments;

public sealed record ProcessedEventSnapshot(
    string EventId,
    int OrderId,
    decimal Amount,
    PaymentStatus PaymentStatus,
    ProcessingState State,
    DateTimeOffset ReceivedAtUtc,
    DateTimeOffset? ProcessedAtUtc,
    int FailedAttempts)
{
    public static ProcessedEventSnapshot From(ProcessedEvent processedEvent) => new(
        processedEvent.EventId.Value,
        processedEvent.OrderId,
        processedEvent.Amount.Value,
        processedEvent.PaymentStatus,
        processedEvent.State,
        processedEvent.ReceivedAtUtc,
        processedEvent.ProcessedAtUtc,
        processedEvent.FailedAttempts);
}
