namespace PaymentsWebhook.Domain.Payments;

public sealed record ProcessedEventKey(EventId EventId, int OrderId);
