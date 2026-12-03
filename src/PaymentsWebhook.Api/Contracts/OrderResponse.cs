using PaymentsWebhook.Application.Orders.GetOrderDetails;
using PaymentsWebhook.Domain.Orders;

namespace PaymentsWebhook.Api.Contracts;

public sealed record OrderResponse(
    int OrderId,
    decimal TotalAmount,
    decimal AmountPaid,
    decimal RemainingAmount,
    OrderStatus Status,
    IReadOnlyList<PaymentEventView> Payments)
{
    public static OrderResponse From(OrderDetails details) => new(
        details.OrderId,
        details.TotalAmount,
        details.AmountPaid,
        details.RemainingAmount,
        details.Status,
        [.. details.Payments.Select(PaymentEventView.From)]);
}
