namespace PaymentsWebhook.Application.Abstractions;

public interface IPaymentEventEnqueuedNotifier
{
    void NotifyEventEnqueued();
}
