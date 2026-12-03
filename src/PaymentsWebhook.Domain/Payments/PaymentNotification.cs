namespace PaymentsWebhook.Domain.Payments;

public sealed record PaymentNotification(EventId EventId, int OrderId, PaymentAmount Amount, PaymentStatus Status);
