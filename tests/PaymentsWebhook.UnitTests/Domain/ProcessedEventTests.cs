using PaymentsWebhook.Domain.Common;
using PaymentsWebhook.Domain.Payments;
using PaymentsWebhook.UnitTests.Support;
using Shouldly;

namespace PaymentsWebhook.UnitTests.Domain;

public sealed class ProcessedEventTests
{
    private static readonly DateTimeOffset ReceivedAtUtc = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Enqueue_creates_a_pending_event()
    {
        var processedEvent = ProcessedEvent.Enqueue(Notifications.Approved("evt_001", 1042, 200m), ReceivedAtUtc);

        processedEvent.State.ShouldBe(ProcessingState.Pending);
        processedEvent.ReceivedAtUtc.ShouldBe(ReceivedAtUtc);
        processedEvent.ProcessedAtUtc.ShouldBeNull();
    }

    [Fact]
    public void MarkProcessed_records_processing_time()
    {
        var processedEvent = ProcessedEvent.Enqueue(Notifications.Approved("evt_001", 1042, 200m), ReceivedAtUtc);

        processedEvent.MarkProcessed(ReceivedAtUtc.AddSeconds(1));

        processedEvent.State.ShouldBe(ProcessingState.Processed);
        processedEvent.ProcessedAtUtc.ShouldBe(ReceivedAtUtc.AddSeconds(1));
    }

    [Fact]
    public void MarkProcessed_twice_is_not_allowed()
    {
        var processedEvent = ProcessedEvent.Enqueue(Notifications.Approved("evt_001", 1042, 200m), ReceivedAtUtc);
        processedEvent.MarkProcessed(ReceivedAtUtc);

        Should.Throw<DomainException>(() => processedEvent.MarkProcessed(ReceivedAtUtc));
    }

    [Fact]
    public void RegisterFailure_keeps_event_pending_until_max_attempts()
    {
        var processedEvent = ProcessedEvent.Enqueue(Notifications.Approved("evt_001", 1042, 200m), ReceivedAtUtc);

        processedEvent.RegisterFailure("boom", maxAttempts: 2);
        processedEvent.State.ShouldBe(ProcessingState.Pending);

        processedEvent.RegisterFailure("boom again", maxAttempts: 2);
        processedEvent.State.ShouldBe(ProcessingState.Failed);
        processedEvent.FailedAttempts.ShouldBe(2);
        processedEvent.LastError.ShouldBe("boom again");
    }
}
