using PaymentsWebhook.Domain.Common;

namespace PaymentsWebhook.Domain.Orders;

public sealed class InvalidOrderStatusTransitionException(OrderStatus from, OrderStatus to)
    : DomainException($"Order status cannot transition from '{from}' to '{to}'.")
{
    public OrderStatus From { get; } = from;

    public OrderStatus To { get; } = to;
}
