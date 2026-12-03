namespace PaymentsWebhook.Application.Payments.Process;

public interface IPaymentEventQueueProcessor
{
    Task<int> ProcessPendingBatchAsync(CancellationToken cancellationToken);
}
