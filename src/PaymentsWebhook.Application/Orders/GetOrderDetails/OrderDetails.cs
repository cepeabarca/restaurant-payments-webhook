using PaymentsWebhook.Application.Payments;
using PaymentsWebhook.Application.Payments.Receive;
using PaymentsWebhook.Domain.Orders;
using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.Application.Orders.GetOrderDetails;

public sealed record OrderDetails(
    int OrderId,
    decimal TotalAmount,
    decimal AmountPaid,
    decimal RemainingAmount,
    OrderStatus Status,
    IReadOnlyList<ProcessedEventSnapshot> Payments)
{
    public static OrderDetails From(Order order, IEnumerable<ProcessedEvent> payments) => new(
        order.Id,
        order.TotalAmount,
        order.AmountPaid,
        order.RemainingAmount,
        order.Status,
        [.. payments.OrderBy(payment => payment.ReceivedAtUtc).Select(ProcessedEventSnapshot.From)]);
}

public union OrderLookupResult(OrderDetails, OrderNotFound);
