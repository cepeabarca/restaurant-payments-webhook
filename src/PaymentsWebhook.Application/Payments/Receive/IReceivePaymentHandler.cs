namespace PaymentsWebhook.Application.Payments.Receive;

public interface IReceivePaymentHandler
{
    Task<ReceivePaymentOutcome> HandleAsync(ReceivePaymentCommand command, CancellationToken cancellationToken);
}
