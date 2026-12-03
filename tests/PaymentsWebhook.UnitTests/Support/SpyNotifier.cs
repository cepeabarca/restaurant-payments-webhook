using PaymentsWebhook.Application.Abstractions;

namespace PaymentsWebhook.UnitTests.Support;

internal sealed class SpyNotifier : IPaymentEventEnqueuedNotifier
{
    public int NotificationCount { get; private set; }

    public void NotifyEventEnqueued() => NotificationCount++;
}
