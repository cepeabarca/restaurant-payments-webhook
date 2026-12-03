namespace PaymentsWebhook.TestSupport;

public sealed record PaymentEventBody(
    string EventId,
    int OrderId,
    decimal Amount,
    string PaymentStatus,
    string ProcessingState,
    DateTimeOffset ReceivedAtUtc,
    DateTimeOffset? ProcessedAtUtc);

public sealed record WebhookResponseBody(string Type, PaymentEventBody Event, string OrderUrl);

public sealed record OrderBody(
    int OrderId,
    decimal TotalAmount,
    decimal AmountPaid,
    decimal RemainingAmount,
    string Status,
    PaymentEventBody[] Payments)
{
    public override string ToString() =>
        $"{{ status: {Status}, amountPaid: {AmountPaid}, payments: [{string.Join(", ", Payments.Select(p => $"{p.EventId}:{p.ProcessingState}"))}] }}";
}

public sealed record ValidationProblemBody(int Status, Dictionary<string, string[]> Errors);

public sealed record ProblemBody(int Status, string Title, string? Detail);
