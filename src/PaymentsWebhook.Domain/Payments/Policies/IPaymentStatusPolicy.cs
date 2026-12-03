using PaymentsWebhook.Domain.Orders;

namespace PaymentsWebhook.Domain.Payments.Policies;

public interface IPaymentStatusPolicy
{
    PaymentStatus Handles { get; }

    void ApplyTo(Order order, PaymentAmount amount);
}
