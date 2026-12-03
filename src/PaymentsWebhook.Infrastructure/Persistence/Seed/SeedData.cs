using PaymentsWebhook.Domain.Orders;
using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.Infrastructure.Persistence.Seed;

public static class SeedData
{
    private static readonly DateTimeOffset SeededAtUtc = new(2026, 11, 1, 12, 0, 0, TimeSpan.Zero);

    public static object[] Orders { get; } =
    [
        SeedOrder(id: 1042, totalAmount: 500.00m, amountPaid: 0m, OrderStatus.Pending, version: 0),
        SeedOrder(id: 1043, totalAmount: 200.00m, amountPaid: 0m, OrderStatus.Pending, version: 0),
        SeedOrder(id: 1044, totalAmount: 120.00m, amountPaid: 0m, OrderStatus.Pending, version: 0),
        SeedOrder(id: 1045, totalAmount: 300.00m, amountPaid: 100.00m, OrderStatus.PartiallyPaid, version: 1),
        SeedOrder(id: 1046, totalAmount: 90.00m, amountPaid: 90.00m, OrderStatus.Paid, version: 1),
    ];

    public static object[] ProcessedEvents { get; } =
    [
        SeedProcessedEvent("evt_seed_001", orderId: 1045, amount: 100.00m, PaymentStatus.Approved),
        SeedProcessedEvent("evt_seed_002", orderId: 1046, amount: 90.00m, PaymentStatus.Approved),
        SeedProcessedEvent("evt_seed_003", orderId: 1046, amount: 90.00m, PaymentStatus.Rejected),
    ];

    private static object SeedOrder(int id, decimal totalAmount, decimal amountPaid, OrderStatus status, int version) =>
        new
        {
            Id = id,
            TotalAmount = totalAmount,
            AmountPaid = amountPaid,
            Status = status,
            Version = version,
        };

    private static object SeedProcessedEvent(string eventId, int orderId, decimal amount, PaymentStatus status) =>
        new
        {
            EventId = EventId.From(eventId),
            OrderId = orderId,
            Amount = PaymentAmount.From(amount),
            PaymentStatus = status,
            State = ProcessingState.Processed,
            ReceivedAtUtc = SeededAtUtc,
            ProcessedAtUtc = (DateTimeOffset?)SeededAtUtc,
            FailedAttempts = 0,
            LastError = (string?)null,
            Version = 1,
        };
}
