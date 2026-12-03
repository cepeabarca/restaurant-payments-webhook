namespace PaymentsWebhook.Domain.Payments.Policies;

public sealed class PaymentStatusPolicyRegistry
{
    private readonly IReadOnlyDictionary<PaymentStatus, IPaymentStatusPolicy> policiesByStatus;

    public PaymentStatusPolicyRegistry(IEnumerable<IPaymentStatusPolicy> policies)
    {
        policiesByStatus = policies.ToDictionary(policy => policy.Handles);
        EnsureEveryStatusHasPolicy();
    }

    public IPaymentStatusPolicy For(PaymentStatus status) => policiesByStatus[status];

    private void EnsureEveryStatusHasPolicy()
    {
        var statusesWithoutPolicy = Enum.GetValues<PaymentStatus>().Except(policiesByStatus.Keys).ToArray();
        if (statusesWithoutPolicy.Length > 0)
        {
            throw new InvalidOperationException(
                $"Missing payment status policies for: {string.Join(", ", statusesWithoutPolicy)}.");
        }
    }
}
