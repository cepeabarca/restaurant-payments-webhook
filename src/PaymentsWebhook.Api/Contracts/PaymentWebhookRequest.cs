using PaymentsWebhook.Application.Payments.Receive;

namespace PaymentsWebhook.Api.Contracts;

public sealed record PaymentWebhookRequest(string? EventId, int? OrderId, decimal? Amount, string? Status)
{
    public ReceivePaymentCommand ToCommand() => new(EventId, OrderId, Amount, Status);
}
