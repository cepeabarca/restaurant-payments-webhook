using PaymentsWebhook.Domain.Common;

namespace PaymentsWebhook.Domain.Payments;

public sealed class ProcessedEvent
{
    public const int MaxErrorLength = 1000;

    private ProcessedEvent()
    {
    }

    public EventId EventId { get; private set; } = null!;

    public int OrderId { get; private set; }

    public PaymentAmount Amount { get; private set; } = null!;

    public PaymentStatus PaymentStatus { get; private set; }

    public ProcessingState State { get; private set; }

    public DateTimeOffset ReceivedAtUtc { get; private set; }

    public DateTimeOffset? ProcessedAtUtc { get; private set; }

    public int FailedAttempts { get; private set; }

    public string? LastError { get; private set; }

    public int Version { get; private set; }

    public ProcessedEventKey Key => new(EventId, OrderId);

    public static ProcessedEvent Enqueue(PaymentNotification notification, DateTimeOffset receivedAtUtc) => new()
    {
        EventId = notification.EventId,
        OrderId = notification.OrderId,
        Amount = notification.Amount,
        PaymentStatus = notification.Status,
        State = ProcessingState.Pending,
        ReceivedAtUtc = receivedAtUtc,
    };

    public void MarkProcessed(DateTimeOffset processedAtUtc)
    {
        EnsurePending();
        State = ProcessingState.Processed;
        ProcessedAtUtc = processedAtUtc;
        Version++;
    }

    public void RegisterFailure(string error, int maxAttempts)
    {
        EnsurePending();
        FailedAttempts++;
        LastError = Truncate(error);
        State = FailedAttempts >= maxAttempts ? ProcessingState.Failed : ProcessingState.Pending;
        Version++;
    }

    private void EnsurePending()
    {
        if (State != ProcessingState.Pending)
        {
            throw new DomainException($"Event '{EventId}' for order {OrderId} is already {State}.");
        }
    }

    private static string Truncate(string error) =>
        error.Length <= MaxErrorLength ? error : error[..MaxErrorLength];
}
