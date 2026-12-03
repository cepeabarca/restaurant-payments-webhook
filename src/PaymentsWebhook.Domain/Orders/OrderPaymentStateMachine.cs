namespace PaymentsWebhook.Domain.Orders;

public static class OrderPaymentStateMachine
{
    private static readonly IReadOnlyDictionary<OrderStatus, OrderStatus[]> AllowedTransitions =
        new Dictionary<OrderStatus, OrderStatus[]>
        {
            [OrderStatus.Pending] = [OrderStatus.PartiallyPaid, OrderStatus.Paid, OrderStatus.Overpaid],
            [OrderStatus.PartiallyPaid] = [OrderStatus.PartiallyPaid, OrderStatus.Paid, OrderStatus.Overpaid],
            [OrderStatus.Paid] = [OrderStatus.Overpaid],
            [OrderStatus.Overpaid] = [OrderStatus.Overpaid],
        };

    public static OrderStatus Transition(OrderStatus current, decimal amountPaid, decimal totalAmount)
    {
        var target = ResolveStatusFor(amountPaid, totalAmount);
        if (!CanTransition(current, target))
        {
            throw new InvalidOrderStatusTransitionException(current, target);
        }

        return target;
    }

    public static bool CanTransition(OrderStatus from, OrderStatus to) =>
        AllowedTransitions.TryGetValue(from, out var targets) && targets.Contains(to);

    private static OrderStatus ResolveStatusFor(decimal amountPaid, decimal totalAmount) => amountPaid switch
    {
        <= 0 => OrderStatus.Pending,
        _ when amountPaid < totalAmount => OrderStatus.PartiallyPaid,
        _ when amountPaid == totalAmount => OrderStatus.Paid,
        _ => OrderStatus.Overpaid,
    };
}
