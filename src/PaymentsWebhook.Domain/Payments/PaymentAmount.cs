using PaymentsWebhook.Domain.Common;

namespace PaymentsWebhook.Domain.Payments;

public sealed record PaymentAmount
{
    public const int MaxDecimalPlaces = 2;

    private PaymentAmount(decimal value) => Value = value;

    public decimal Value { get; }

    public static PaymentAmount From(decimal value)
    {
        if (!IsGreaterThanZero(value))
        {
            throw new DomainException("Payment amount must be greater than zero.");
        }

        if (!HasValidPrecision(value))
        {
            throw new DomainException($"Payment amount cannot have more than {MaxDecimalPlaces} decimal places.");
        }

        return new PaymentAmount(value);
    }

    public static bool IsGreaterThanZero(decimal value) => value > 0;

    public static bool HasValidPrecision(decimal value) => decimal.Round(value, MaxDecimalPlaces) == value;

    public override string ToString() => Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
}
