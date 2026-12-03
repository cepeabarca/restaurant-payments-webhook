using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.Application.Payments.Receive;

public sealed record PaymentAccepted(ProcessedEventSnapshot Event);

public sealed record DuplicatePayment(ProcessedEventSnapshot Event);

public sealed record OrderNotFound(int OrderId);

public sealed record InvalidPayment(IReadOnlyDictionary<string, string[]> Errors);

public union ReceivePaymentOutcome(PaymentAccepted, DuplicatePayment, OrderNotFound, InvalidPayment);

public union PaymentValidationResult(PaymentNotification, InvalidPayment);
