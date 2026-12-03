using PaymentsWebhook.Domain.Orders;

namespace PaymentsWebhook.Domain.Payments.Policies;

public sealed class RejectedPaymentPolicy : IPaymentStatusPolicy
{
    public PaymentStatus Handles => PaymentStatus.Rejected;

    public void ApplyTo(Order order, PaymentAmount amount)
    {
    }
}
