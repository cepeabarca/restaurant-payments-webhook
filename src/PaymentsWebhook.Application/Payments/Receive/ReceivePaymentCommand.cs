namespace PaymentsWebhook.Application.Payments.Receive;

public sealed record ReceivePaymentCommand(string? EventId, int? OrderId, decimal? Amount, string? Status);
