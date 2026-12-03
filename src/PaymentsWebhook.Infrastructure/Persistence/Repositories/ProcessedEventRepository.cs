using Microsoft.EntityFrameworkCore;
using PaymentsWebhook.Application.Abstractions;
using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.Infrastructure.Persistence.Repositories;

internal sealed class ProcessedEventRepository(PaymentsDbContext dbContext)
    : IPaymentEventInbox, IPendingPaymentEventQueue
{
    public Task<ProcessedEvent?> FindAsync(ProcessedEventKey key, CancellationToken cancellationToken) =>
        dbContext.ProcessedEvents.SingleOrDefaultAsync(
            processedEvent => processedEvent.EventId == key.EventId && processedEvent.OrderId == key.OrderId,
            cancellationToken);

    public void Add(ProcessedEvent processedEvent) => dbContext.ProcessedEvents.Add(processedEvent);

    public async Task<IReadOnlyList<ProcessedEventKey>> GetPendingKeysAsync(
        int batchSize,
        CancellationToken cancellationToken)
    {
        var pendingKeys = await dbContext.ProcessedEvents
            .AsNoTracking()
            .Where(processedEvent => processedEvent.State == ProcessingState.Pending)
            .OrderBy(processedEvent => processedEvent.ReceivedAtUtc)
            .Take(batchSize)
            .Select(processedEvent => new { processedEvent.EventId, processedEvent.OrderId })
            .ToListAsync(cancellationToken);
        return [.. pendingKeys.Select(pendingKey => new ProcessedEventKey(pendingKey.EventId, pendingKey.OrderId))];
    }

    public Task<ProcessedEvent?> FindPendingAsync(ProcessedEventKey key, CancellationToken cancellationToken) =>
        dbContext.ProcessedEvents.SingleOrDefaultAsync(
            processedEvent => processedEvent.EventId == key.EventId
                && processedEvent.OrderId == key.OrderId
                && processedEvent.State == ProcessingState.Pending,
            cancellationToken);
}
