namespace PaymentsWebhook.Domain.Payments;

public static class PaymentStatusParser
{
    private static readonly IReadOnlyDictionary<string, PaymentStatus> StatusesByName =
        Enum.GetValues<PaymentStatus>().ToDictionary(ToWireName, status => status, StringComparer.OrdinalIgnoreCase);

    public static IReadOnlyCollection<string> SupportedNames { get; } = [.. StatusesByName.Keys];

    public static bool TryParse(string? value, out PaymentStatus status)
    {
        status = default;
        return value is not null && StatusesByName.TryGetValue(value, out status);
    }

    public static string ToWireName(PaymentStatus status) => status.ToString().ToLowerInvariant();
}
