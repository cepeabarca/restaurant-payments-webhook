using PaymentsWebhook.Application.Payments;
using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.Api.Contracts;

public sealed record PaymentEventView(
    string EventId,
    int OrderId,
    decimal Amount,
    PaymentStatus PaymentStatus,
    ProcessingState ProcessingState,
    DateTimeOffset ReceivedAtUtc,
    DateTimeOffset? ProcessedAtUtc)
{
    public static PaymentEventView From(ProcessedEventSnapshot snapshot) => new(
        snapshot.EventId,
        snapshot.OrderId,
        snapshot.Amount,
        snapshot.PaymentStatus,
        snapshot.State,
        snapshot.ReceivedAtUtc,
        snapshot.ProcessedAtUtc);
}

public sealed record PaymentAcceptedResponse(PaymentEventView Event, string OrderUrl)
{
    public string Type => "accepted";
}

public sealed record DuplicatePaymentResponse(PaymentEventView Event, string OrderUrl)
{
    public string Type => "duplicate";
}

public union PaymentWebhookResponse(PaymentAcceptedResponse, DuplicatePaymentResponse);
