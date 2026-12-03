using PaymentsWebhook.TestSupport;
using Shouldly;

namespace PaymentsWebhook.E2ETests;

public sealed class SeedDataTests(InMemoryApiFactory factory)
{
    private readonly PaymentsApiClient api = factory.CreateAuthorizedClient();

    [Fact]
    public async Task Example_orders_are_seeded()
    {
        var order = await api.GetOrderAsync(1042, TestContext.Current.CancellationToken);

        order.TotalAmount.ShouldBe(500.00m);
    }

    [Fact]
    public async Task Partially_paid_example_order_has_its_processed_event()
    {
        var order = await api.GetOrderAsync(1045, TestContext.Current.CancellationToken);

        order.Status.ShouldBe("partiallyPaid");
        order.AmountPaid.ShouldBe(100.00m);
        order.Payments.Single().EventId.ShouldBe("evt_seed_001");
    }

    [Fact]
    public async Task Paid_example_order_keeps_approved_and_rejected_events()
    {
        var order = await api.GetOrderAsync(1046, TestContext.Current.CancellationToken);

        order.Status.ShouldBe("paid");
        order.Payments.Select(payment => payment.PaymentStatus).ShouldBe(["approved", "rejected"], ignoreOrder: true);
    }
}
