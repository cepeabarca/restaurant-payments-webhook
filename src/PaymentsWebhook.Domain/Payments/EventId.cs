using PaymentsWebhook.Domain.Common;

namespace PaymentsWebhook.Domain.Payments;

public sealed record EventId
{
    public const int MaxLength = 100;

    private EventId(string value) => Value = value;

    public string Value { get; }

    public static EventId From(string value)
    {
        if (!IsValid(value))
        {
            throw new DomainException($"Event id is required and cannot exceed {MaxLength} characters.");
        }

        return new EventId(value);
    }

    public static bool IsValid(string? value) => !string.IsNullOrWhiteSpace(value) && value.Length <= MaxLength;

    public override string ToString() => Value;
}
