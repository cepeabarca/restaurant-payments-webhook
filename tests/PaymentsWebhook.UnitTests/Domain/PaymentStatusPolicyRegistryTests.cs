using PaymentsWebhook.Domain.Payments;
using PaymentsWebhook.Domain.Payments.Policies;
using Shouldly;

namespace PaymentsWebhook.UnitTests.Domain;

public sealed class PaymentStatusPolicyRegistryTests
{
    [Fact]
    public void Resolves_the_policy_for_each_status()
    {
        var registry = new PaymentStatusPolicyRegistry([new ApprovedPaymentPolicy(), new RejectedPaymentPolicy()]);

        registry.For(PaymentStatus.Approved).ShouldBeOfType<ApprovedPaymentPolicy>();
        registry.For(PaymentStatus.Rejected).ShouldBeOfType<RejectedPaymentPolicy>();
    }

    [Fact]
    public void Fails_fast_when_a_status_has_no_policy()
    {
        Should.Throw<InvalidOperationException>(() => new PaymentStatusPolicyRegistry([new ApprovedPaymentPolicy()]))
            .Message.ShouldContain(nameof(PaymentStatus.Rejected));
    }
}
