using PaymentsWebhook.Domain.Common;
using PaymentsWebhook.Domain.Orders;
using PaymentsWebhook.Domain.Payments;
using Shouldly;

namespace PaymentsWebhook.UnitTests.Domain;

public sealed class OrderTests
{
    [Fact]
    public void Create_starts_pending_with_nothing_paid()
    {
        var order = Order.Create(1042, 500m);

        order.Status.ShouldBe(OrderStatus.Pending);
        order.AmountPaid.ShouldBe(0m);
        order.RemainingAmount.ShouldBe(500m);
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(-1, 100)]
    [InlineData(1, 0)]
    [InlineData(1, -10)]
    public void Create_rejects_invalid_id_or_total(int id, decimal totalAmount)
    {
        Should.Throw<DomainException>(() => Order.Create(id, totalAmount));
    }

    [Fact]
    public void Approved_payments_accumulate_until_paid()
    {
        var order = Order.Create(1042, 500m);

        order.RegisterApprovedPayment(PaymentAmount.From(200m));
        order.Status.ShouldBe(OrderStatus.PartiallyPaid);

        order.RegisterApprovedPayment(PaymentAmount.From(300m));
        order.Status.ShouldBe(OrderStatus.Paid);
        order.AmountPaid.ShouldBe(500m);
        order.RemainingAmount.ShouldBe(0m);
    }

    [Fact]
    public void Payment_above_total_marks_order_overpaid()
    {
        var order = Order.Create(1042, 500m);

        order.RegisterApprovedPayment(PaymentAmount.From(650m));

        order.Status.ShouldBe(OrderStatus.Overpaid);
        order.AmountPaid.ShouldBe(650m);
        order.RemainingAmount.ShouldBe(0m);
    }

    [Fact]
    public void Payment_on_paid_order_marks_it_overpaid()
    {
        var order = Order.Create(1042, 100m);
        order.RegisterApprovedPayment(PaymentAmount.From(100m));

        order.RegisterApprovedPayment(PaymentAmount.From(0.01m));

        order.Status.ShouldBe(OrderStatus.Overpaid);
    }

    [Fact]
    public void Every_applied_payment_increments_the_version()
    {
        var order = Order.Create(1042, 500m);

        order.RegisterApprovedPayment(PaymentAmount.From(10m));
        order.RegisterApprovedPayment(PaymentAmount.From(10m));

        order.Version.ShouldBe(2);
    }
}
