using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.Application.Payments.Receive;

public sealed class ReceivePaymentCommandValidator
{
    public PaymentValidationResult Validate(ReceivePaymentCommand command)
    {
        var errors = CollectErrors(command);
        if (errors.Count > 0
            || command is not { EventId: { } eventId, OrderId: { } orderId, Amount: { } amount }
            || !PaymentStatusParser.TryParse(command.Status, out var status))
        {
            return new InvalidPayment(errors);
        }

        return new PaymentNotification(EventId.From(eventId), orderId, PaymentAmount.From(amount), status);
    }

    private static Dictionary<string, string[]> CollectErrors(ReceivePaymentCommand command)
    {
        (string Field, string? Error)[] checks =
        [
            ("eventId", ValidateEventId(command.EventId)),
            ("orderId", ValidateOrderId(command.OrderId)),
            ("amount", ValidateAmount(command.Amount)),
            ("status", ValidateStatus(command.Status)),
        ];

        return checks
            .Where(check => check.Error is not null)
            .ToDictionary(check => check.Field, check => new[] { check.Error! });
    }

    private static string? ValidateEventId(string? eventId) => eventId switch
    {
        null => "eventId is required.",
        _ when !EventId.IsValid(eventId) => $"eventId must be non-empty and at most {EventId.MaxLength} characters.",
        _ => null,
    };

    private static string? ValidateOrderId(int? orderId) => orderId switch
    {
        null => "orderId is required.",
        <= 0 => "orderId must be greater than zero.",
        _ => null,
    };

    private static string? ValidateAmount(decimal? amount) => amount switch
    {
        null => "amount is required.",
        { } value when !PaymentAmount.IsGreaterThanZero(value) => "amount must be greater than zero.",
        { } value when !PaymentAmount.HasValidPrecision(value) =>
            $"amount cannot have more than {PaymentAmount.MaxDecimalPlaces} decimal places.",
        _ => null,
    };

    private static string? ValidateStatus(string? status) => status switch
    {
        null => "status is required.",
        _ when !PaymentStatusParser.TryParse(status, out _) =>
            $"status must be one of: {string.Join(", ", PaymentStatusParser.SupportedNames)}.",
        _ => null,
    };
}
