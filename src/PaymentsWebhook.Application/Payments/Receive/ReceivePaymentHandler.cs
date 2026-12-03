using PaymentsWebhook.Application.Abstractions;
using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.Application.Payments.Receive;

public sealed class ReceivePaymentHandler(
    ReceivePaymentCommandValidator validator,
    IOrderRepository orders,
    IPaymentEventInbox inbox,
    IUnitOfWork unitOfWork,
    IPaymentEventEnqueuedNotifier notifier,
    TimeProvider timeProvider) : IReceivePaymentHandler
{
    public async Task<ReceivePaymentOutcome> HandleAsync(
        ReceivePaymentCommand command,
        CancellationToken cancellationToken) => validator.Validate(command) switch
        {
            PaymentNotification notification => await ReceiveAsync(notification, cancellationToken),
            InvalidPayment invalidPayment => invalidPayment,
        };

    private async Task<ReceivePaymentOutcome> ReceiveAsync(
        PaymentNotification notification,
        CancellationToken cancellationToken)
    {
        if (!await orders.ExistsAsync(notification.OrderId, cancellationToken))
        {
            return new OrderNotFound(notification.OrderId);
        }

        var key = new ProcessedEventKey(notification.EventId, notification.OrderId);
        var existingEvent = await inbox.FindAsync(key, cancellationToken);
        if (existingEvent is not null)
        {
            return ToDuplicate(existingEvent);
        }

        return await EnqueueAsync(notification, cancellationToken);
    }

    private async Task<ReceivePaymentOutcome> EnqueueAsync(
        PaymentNotification notification,
        CancellationToken cancellationToken)
    {
        var processedEvent = ProcessedEvent.Enqueue(notification, timeProvider.GetUtcNow());
        inbox.Add(processedEvent);
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DuplicateEntryException)
        {
            return await ResolveConcurrentDuplicateAsync(processedEvent.Key, cancellationToken);
        }

        notifier.NotifyEventEnqueued();
        return new PaymentAccepted(ProcessedEventSnapshot.From(processedEvent));
    }

    private async Task<ReceivePaymentOutcome> ResolveConcurrentDuplicateAsync(
        ProcessedEventKey key,
        CancellationToken cancellationToken)
    {
        unitOfWork.DiscardChanges();
        var winningEvent = await inbox.FindAsync(key, cancellationToken)
            ?? throw new InvalidOperationException($"Duplicate event '{key.EventId}' could not be reloaded.");
        return ToDuplicate(winningEvent);
    }

    private static DuplicatePayment ToDuplicate(ProcessedEvent processedEvent) =>
        new(ProcessedEventSnapshot.From(processedEvent));
}
