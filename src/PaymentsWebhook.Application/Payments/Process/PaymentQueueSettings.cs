namespace PaymentsWebhook.Application.Payments.Process;

public sealed class PaymentQueueSettings
{
    public const string SectionName = "PaymentQueue";

    public int BatchSize { get; init; } = 50;

    public int MaxAttempts { get; init; } = 5;

    public int PollingIntervalInMilliseconds { get; init; } = 1000;
}
