using PaymentsWebhook.Application.Abstractions;
using PaymentsWebhook.Domain.Orders;
using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.UnitTests.Support;

internal sealed class InMemoryStore
    : IOrderRepository, IPaymentEventInbox, IPendingPaymentEventQueue, IUnitOfWork
{
    private readonly Dictionary<int, Order> orders = [];
    private readonly Dictionary<ProcessedEventKey, ProcessedEvent> events = [];
    private readonly List<ProcessedEvent> uncommittedEvents = [];

    public Queue<Exception> SaveFailures { get; } = new();

    public int SaveCount { get; private set; }

    public IReadOnlyCollection<ProcessedEvent> CommittedEvents => events.Values;

    public Order AddOrder(Order order)
    {
        orders[order.Id] = order;
        return order;
    }

    public ProcessedEvent AddCommittedEvent(ProcessedEvent processedEvent)
    {
        events[processedEvent.Key] = processedEvent;
        return processedEvent;
    }

    public Task<Order?> FindByIdAsync(int orderId, CancellationToken cancellationToken) =>
        Task.FromResult(orders.GetValueOrDefault(orderId));

    public Task<bool> ExistsAsync(int orderId, CancellationToken cancellationToken) =>
        Task.FromResult(orders.ContainsKey(orderId));

    public Task<ProcessedEvent?> FindAsync(ProcessedEventKey key, CancellationToken cancellationToken) =>
        Task.FromResult(events.GetValueOrDefault(key));

    public void Add(ProcessedEvent processedEvent) => uncommittedEvents.Add(processedEvent);

    public Task<IReadOnlyList<ProcessedEventKey>> GetPendingKeysAsync(int batchSize, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ProcessedEventKey>>(
            [.. events.Values.Where(IsPending).OrderBy(e => e.ReceivedAtUtc).Take(batchSize).Select(e => e.Key)]);

    public Task<ProcessedEvent?> FindPendingAsync(ProcessedEventKey key, CancellationToken cancellationToken) =>
        Task.FromResult(events.GetValueOrDefault(key) is { State: ProcessingState.Pending } pending ? pending : null);

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCount++;
        if (SaveFailures.TryDequeue(out var failure))
        {
            throw failure;
        }

        uncommittedEvents.ForEach(processedEvent => events[processedEvent.Key] = processedEvent);
        uncommittedEvents.Clear();
        return Task.CompletedTask;
    }

    public void DiscardChanges() => uncommittedEvents.Clear();

    private static bool IsPending(ProcessedEvent processedEvent) => processedEvent.State == ProcessingState.Pending;
}
