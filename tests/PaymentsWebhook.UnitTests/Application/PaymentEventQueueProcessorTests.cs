using Microsoft.Extensions.Options;
using PaymentsWebhook.Application.Abstractions;
using PaymentsWebhook.Application.Payments.Process;
using PaymentsWebhook.Domain.Orders;
using PaymentsWebhook.Domain.Payments;
using PaymentsWebhook.Domain.Payments.Policies;
using PaymentsWebhook.UnitTests.Support;
using Shouldly;

namespace PaymentsWebhook.UnitTests.Application;

public sealed class PaymentEventQueueProcessorTests
{
    private static readonly DateTimeOffset NowUtc = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);
    private readonly InMemoryStore store = new();
    private readonly Order order;
    private readonly PaymentEventQueueProcessor processor;

    public PaymentEventQueueProcessorTests()
    {
        order = store.AddOrder(Order.Create(1042, 500m));
        var policies = new PaymentStatusPolicyRegistry([new ApprovedPaymentPolicy(), new RejectedPaymentPolicy()]);
        var settings = Options.Create(new PaymentQueueSettings { BatchSize = 10, MaxAttempts = 2 });
        processor = new PaymentEventQueueProcessor(
            store, store, store, policies, new FixedTimeProvider(NowUtc), settings);
    }

    [Fact]
    public async Task Approved_event_adds_amount_and_is_marked_processed()
    {
        var pending = Enqueue(Notifications.Approved("evt_001", 1042, 200m));

        var processedCount = await processor.ProcessPendingBatchAsync(TestContext.Current.CancellationToken);

        processedCount.ShouldBe(1);
        order.AmountPaid.ShouldBe(200m);
        order.Status.ShouldBe(OrderStatus.PartiallyPaid);
        pending.State.ShouldBe(ProcessingState.Processed);
        pending.ProcessedAtUtc.ShouldBe(NowUtc);
    }

    [Fact]
    public async Task Rejected_event_changes_nothing_but_is_marked_processed()
    {
        var pending = Enqueue(Notifications.Rejected("evt_001", 1042, 200m));

        await processor.ProcessPendingBatchAsync(TestContext.Current.CancellationToken);

        order.AmountPaid.ShouldBe(0m);
        order.Status.ShouldBe(OrderStatus.Pending);
        pending.State.ShouldBe(ProcessingState.Processed);
    }

    [Fact]
    public async Task Several_events_drive_the_order_through_the_state_machine()
    {
        Enqueue(Notifications.Approved("evt_001", 1042, 200m));
        Enqueue(Notifications.Rejected("evt_002", 1042, 300m), secondsAfterNow: 1);
        Enqueue(Notifications.Approved("evt_003", 1042, 300m), secondsAfterNow: 2);
        Enqueue(Notifications.Approved("evt_004", 1042, 50m), secondsAfterNow: 3);

        var processedCount = await processor.ProcessPendingBatchAsync(TestContext.Current.CancellationToken);

        processedCount.ShouldBe(4);
        order.AmountPaid.ShouldBe(550m);
        order.Status.ShouldBe(OrderStatus.Overpaid);
    }

    [Fact]
    public async Task Concurrency_conflict_leaves_event_pending_for_the_next_poll()
    {
        var pending = Enqueue(Notifications.Approved("evt_001", 1042, 200m));
        store.SaveFailures.Enqueue(new ConcurrencyConflictException(new Exception("row changed")));

        var processedCount = await processor.ProcessPendingBatchAsync(TestContext.Current.CancellationToken);

        processedCount.ShouldBe(0);
        pending.FailedAttempts.ShouldBe(0);
    }

    [Fact]
    public async Task Unexpected_failure_is_recorded_and_event_fails_after_max_attempts()
    {
        var pending = Enqueue(Notifications.Approved("evt_001", 9999, 200m));

        await processor.ProcessPendingBatchAsync(TestContext.Current.CancellationToken);
        pending.State.ShouldBe(ProcessingState.Pending);
        pending.FailedAttempts.ShouldBe(1);

        await processor.ProcessPendingBatchAsync(TestContext.Current.CancellationToken);
        pending.State.ShouldBe(ProcessingState.Failed);
        pending.LastError.ShouldNotBeNullOrWhiteSpace();
    }

    private ProcessedEvent Enqueue(PaymentNotification notification, int secondsAfterNow = 0) =>
        store.AddCommittedEvent(ProcessedEvent.Enqueue(notification, NowUtc.AddSeconds(secondsAfterNow)));
}
