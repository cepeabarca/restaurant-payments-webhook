using PaymentsWebhook.Domain.Common;
using PaymentsWebhook.Domain.Payments;

namespace PaymentsWebhook.Domain.Orders;

public sealed class Order
{
    private Order()
    {
    }

    public int Id { get; private set; }

    public decimal TotalAmount { get; private set; }

    public decimal AmountPaid { get; private set; }

    public OrderStatus Status { get; private set; }

    public int Version { get; private set; }

    public decimal RemainingAmount => Math.Max(TotalAmount - AmountPaid, 0.00m);

    public static Order Create(int id, decimal totalAmount)
    {
        EnsurePositiveId(id);
        EnsurePositiveTotal(totalAmount);
        return new Order { Id = id, TotalAmount = totalAmount, Status = OrderStatus.Pending };
    }

    public void RegisterApprovedPayment(PaymentAmount amount)
    {
        var amountPaidAfterPayment = AmountPaid + amount.Value;
        Status = OrderPaymentStateMachine.Transition(Status, amountPaidAfterPayment, TotalAmount);
        AmountPaid = amountPaidAfterPayment;
        Version++;
    }

    private static void EnsurePositiveId(int id)
    {
        if (id <= 0)
        {
            throw new DomainException("Order id must be greater than zero.");
        }
    }

    private static void EnsurePositiveTotal(decimal totalAmount)
    {
        if (totalAmount <= 0)
        {
            throw new DomainException("Order total amount must be greater than zero.");
        }
    }
}
