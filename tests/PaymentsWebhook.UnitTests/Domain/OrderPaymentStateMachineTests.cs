using PaymentsWebhook.Domain.Orders;
using Shouldly;

namespace PaymentsWebhook.UnitTests.Domain;

public sealed class OrderPaymentStateMachineTests
{
    [Theory]
    [InlineData(OrderStatus.Pending, 100, 500, OrderStatus.PartiallyPaid)]
    [InlineData(OrderStatus.Pending, 500, 500, OrderStatus.Paid)]
    [InlineData(OrderStatus.Pending, 600, 500, OrderStatus.Overpaid)]
    [InlineData(OrderStatus.PartiallyPaid, 300, 500, OrderStatus.PartiallyPaid)]
    [InlineData(OrderStatus.PartiallyPaid, 500, 500, OrderStatus.Paid)]
    [InlineData(OrderStatus.PartiallyPaid, 501, 500, OrderStatus.Overpaid)]
    [InlineData(OrderStatus.Paid, 500.01, 500, OrderStatus.Overpaid)]
    [InlineData(OrderStatus.Overpaid, 900, 500, OrderStatus.Overpaid)]
    public void Transition_resolves_status_from_amount_paid(
        OrderStatus current,
        decimal amountPaid,
        decimal totalAmount,
        OrderStatus expected)
    {
        OrderPaymentStateMachine.Transition(current, amountPaid, totalAmount).ShouldBe(expected);
    }

    [Theory]
    [InlineData(OrderStatus.Paid, 400, 500)]
    [InlineData(OrderStatus.Paid, 500, 500)]
    [InlineData(OrderStatus.Overpaid, 500, 500)]
    [InlineData(OrderStatus.PartiallyPaid, 0, 500)]
    public void Transition_rejects_moving_backwards(OrderStatus current, decimal amountPaid, decimal totalAmount)
    {
        var exception = Should.Throw<InvalidOrderStatusTransitionException>(
            () => OrderPaymentStateMachine.Transition(current, amountPaid, totalAmount));

        exception.From.ShouldBe(current);
    }

    [Theory]
    [InlineData(OrderStatus.Pending, OrderStatus.Pending, false)]
    [InlineData(OrderStatus.Pending, OrderStatus.Paid, true)]
    [InlineData(OrderStatus.Paid, OrderStatus.PartiallyPaid, false)]
    [InlineData(OrderStatus.Overpaid, OrderStatus.Paid, false)]
    public void CanTransition_follows_the_transition_table(OrderStatus from, OrderStatus to, bool expected)
    {
        OrderPaymentStateMachine.CanTransition(from, to).ShouldBe(expected);
    }
}
