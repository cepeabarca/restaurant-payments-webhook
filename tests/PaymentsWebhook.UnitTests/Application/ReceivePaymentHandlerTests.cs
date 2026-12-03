using PaymentsWebhook.Application.Abstractions;
using PaymentsWebhook.Application.Payments.Receive;
using PaymentsWebhook.Domain.Orders;
using PaymentsWebhook.Domain.Payments;
using PaymentsWebhook.UnitTests.Support;
using Shouldly;

namespace PaymentsWebhook.UnitTests.Application;

public sealed class ReceivePaymentHandlerTests
{
    private static readonly DateTimeOffset NowUtc = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);
    private readonly InMemoryStore store = new();
    private readonly SpyNotifier notifier = new();
    private readonly ReceivePaymentHandler handler;

    public ReceivePaymentHandlerTests()
    {
        store.AddOrder(Order.Create(1042, 500m));
        handler = new ReceivePaymentHandler(
            new ReceivePaymentCommandValidator(), store, store, store, notifier, new FixedTimeProvider(NowUtc));
    }

    [Fact]
    public async Task Valid_event_is_enqueued_as_pending_and_worker_is_notified()
    {
        var outcome = await handler.HandleAsync(Command("evt_001", 1042), TestContext.Current.CancellationToken);

        var accepted = outcome.Value.ShouldBeOfType<PaymentAccepted>();
        accepted.Event.State.ShouldBe(ProcessingState.Pending);
        accepted.Event.ReceivedAtUtc.ShouldBe(NowUtc);
        store.CommittedEvents.Count.ShouldBe(1);
        notifier.NotificationCount.ShouldBe(1);
    }

    [Fact]
    public async Task Invalid_command_is_rejected_without_touching_storage()
    {
        var outcome = await handler.HandleAsync(
            new ReceivePaymentCommand("evt_001", 1042, 0m, "approved"),
            TestContext.Current.CancellationToken);

        outcome.Value.ShouldBeOfType<InvalidPayment>();
        store.SaveCount.ShouldBe(0);
    }

    [Fact]
    public async Task Unknown_order_is_reported_as_not_found()
    {
        var outcome = await handler.HandleAsync(Command("evt_001", 9999), TestContext.Current.CancellationToken);

        outcome.Value.ShouldBeOfType<OrderNotFound>().OrderId.ShouldBe(9999);
        store.SaveCount.ShouldBe(0);
    }

    [Fact]
    public async Task Same_event_and_order_is_a_duplicate()
    {
        await handler.HandleAsync(Command("evt_001", 1042), TestContext.Current.CancellationToken);

        var outcome = await handler.HandleAsync(Command("evt_001", 1042), TestContext.Current.CancellationToken);

        outcome.Value.ShouldBeOfType<DuplicatePayment>().Event.EventId.ShouldBe("evt_001");
        store.CommittedEvents.Count.ShouldBe(1);
        notifier.NotificationCount.ShouldBe(1);
    }

    [Fact]
    public async Task Same_event_id_for_another_order_is_a_new_event()
    {
        store.AddOrder(Order.Create(1043, 100m));
        await handler.HandleAsync(Command("evt_001", 1042), TestContext.Current.CancellationToken);

        var outcome = await handler.HandleAsync(Command("evt_001", 1043), TestContext.Current.CancellationToken);

        outcome.Value.ShouldBeOfType<PaymentAccepted>();
        store.CommittedEvents.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Concurrent_duplicate_detected_on_save_returns_the_winning_event()
    {
        var winner = ProcessedEvent.Enqueue(Notifications.Approved("evt_001", 1042, 200m), NowUtc.AddSeconds(-1));
        store.SaveFailures.Enqueue(new DuplicateEntryException(new Exception("unique violation")));
        var racingHandler = new ReceivePaymentHandler(
            new ReceivePaymentCommandValidator(),
            store,
            new InboxThatCommitsWinnerOnAdd(store, winner),
            store,
            notifier,
            new FixedTimeProvider(NowUtc));

        var outcome = await racingHandler.HandleAsync(Command("evt_001", 1042), TestContext.Current.CancellationToken);

        outcome.Value.ShouldBeOfType<DuplicatePayment>().Event.ReceivedAtUtc.ShouldBe(winner.ReceivedAtUtc);
        notifier.NotificationCount.ShouldBe(0);
    }

    private static ReceivePaymentCommand Command(string eventId, int orderId) =>
        new(eventId, orderId, 200.00m, "approved");

    private sealed class InboxThatCommitsWinnerOnAdd(InMemoryStore store, ProcessedEvent winner) : IPaymentEventInbox
    {
        public Task<ProcessedEvent?> FindAsync(ProcessedEventKey key, CancellationToken cancellationToken) =>
            store.FindAsync(key, cancellationToken);

        public void Add(ProcessedEvent processedEvent) => store.AddCommittedEvent(winner);
    }
}
