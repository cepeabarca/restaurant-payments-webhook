using PaymentsWebhook.Domain.Orders;

namespace PaymentsWebhook.Domain.Payments.Policies;

public sealed class ApprovedPaymentPolicy : IPaymentStatusPolicy
{
    public PaymentStatus Handles => PaymentStatus.Approved;

    public void ApplyTo(Order order, PaymentAmount amount) => order.RegisterApprovedPayment(amount);
}
