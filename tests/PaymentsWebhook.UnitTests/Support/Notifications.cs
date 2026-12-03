using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.UnitTests.Support;

internal static class Notifications
{
    public static PaymentNotification Approved(string eventId, int orderId, decimal amount) =>
        new(EventId.From(eventId), orderId, PaymentAmount.From(amount), PaymentStatus.Approved);

    public static PaymentNotification Rejected(string eventId, int orderId, decimal amount) =>
        new(EventId.From(eventId), orderId, PaymentAmount.From(amount), PaymentStatus.Rejected);
}
