using System.Net;
using PaymentsWebhook.TestSupport;
using Shouldly;

namespace PaymentsWebhook.E2ETests;

public sealed class PaymentFlowTests(InMemoryApiFactory factory)
{
    private readonly PaymentsApiClient api = factory.CreateAuthorizedClient();

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Approved_payment_is_accepted_then_processed_into_partially_paid()
    {
        var orderId = await factory.CreateOrderAsync(500m, CancellationToken);

        var response = await api.PostPaymentAsync("evt_001", orderId, 200.00m, "approved", CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        response.Headers.Location.ShouldNotBeNull().ToString().ShouldBe($"/orders/{orderId}");
        var body = await response.ReadBodyAsync<WebhookResponseBody>(CancellationToken);
        body.Type.ShouldBe("accepted");
        body.Event.ProcessingState.ShouldBe("pending");

        var order = await api.WaitForOrderStateAsync(orderId, 1, "partiallyPaid", CancellationToken);
        order.AmountPaid.ShouldBe(200.00m);
    }

    [Fact]
    public async Task Order_walks_the_state_machine_from_pending_to_overpaid()
    {
        var orderId = await factory.CreateOrderAsync(500m, CancellationToken);

        await PayAndWaitAsync(orderId, "evt_a", 200m, expectedEventCount: 1, expectedStatus: "partiallyPaid");
        await PayAndWaitAsync(orderId, "evt_b", 300m, expectedEventCount: 2, expectedStatus: "paid");
        var order = await PayAndWaitAsync(orderId, "evt_c", 50m, expectedEventCount: 3, expectedStatus: "overpaid");

        order.AmountPaid.ShouldBe(550m);
        order.RemainingAmount.ShouldBe(0m);
    }

    [Fact]
    public async Task Rejected_payment_changes_nothing_but_is_recorded_as_processed()
    {
        var orderId = await factory.CreateOrderAsync(500m, CancellationToken);

        var response = await api.PostPaymentAsync("evt_rejected", orderId, 200m, "rejected", CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        var order = await api.WaitForProcessedEventsAsync(orderId, expectedEventCount: 1, CancellationToken);
        order.AmountPaid.ShouldBe(0m);
        order.Status.ShouldBe("pending");
        order.Payments.Single().PaymentStatus.ShouldBe("rejected");
    }

    [Fact]
    public async Task Repeated_event_is_idempotent_and_returns_duplicate()
    {
        var orderId = await factory.CreateOrderAsync(500m, CancellationToken);
        await api.PostPaymentAsync("evt_dup", orderId, 200m, "approved", CancellationToken);
        await api.WaitForOrderStateAsync(orderId, 1, "partiallyPaid", CancellationToken);

        var response = await api.PostPaymentAsync("evt_dup", orderId, 200m, "approved", CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.ReadBodyAsync<WebhookResponseBody>(CancellationToken);
        body.Type.ShouldBe("duplicate");
        body.Event.ProcessingState.ShouldBe("processed");
        var order = await api.GetOrderAsync(orderId, CancellationToken);
        order.AmountPaid.ShouldBe(200m);
        order.Payments.Length.ShouldBe(1);
    }

    [Fact]
    public async Task Repeated_rejected_event_is_also_a_duplicate()
    {
        var orderId = await factory.CreateOrderAsync(500m, CancellationToken);
        await api.PostPaymentAsync("evt_rej_dup", orderId, 200m, "rejected", CancellationToken);

        var response = await api.PostPaymentAsync("evt_rej_dup", orderId, 200m, "rejected", CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.ReadBodyAsync<WebhookResponseBody>(CancellationToken)).Type.ShouldBe("duplicate");
    }

    [Fact]
    public async Task Same_event_id_on_different_orders_is_processed_for_each_order()
    {
        var firstOrderId = await factory.CreateOrderAsync(500m, CancellationToken);
        var secondOrderId = await factory.CreateOrderAsync(100m, CancellationToken);

        var first = await api.PostPaymentAsync("evt_shared", firstOrderId, 100m, "approved", CancellationToken);
        var second = await api.PostPaymentAsync("evt_shared", secondOrderId, 100m, "approved", CancellationToken);

        first.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        second.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        (await api.WaitForOrderStateAsync(firstOrderId, 1, "partiallyPaid", CancellationToken)).AmountPaid.ShouldBe(100m);
        (await api.WaitForOrderStateAsync(secondOrderId, 1, "paid", CancellationToken)).AmountPaid.ShouldBe(100m);
    }

    private async Task<OrderBody> PayAndWaitAsync(
        int orderId,
        string eventId,
        decimal amount,
        int expectedEventCount,
        string expectedStatus)
    {
        var response = await api.PostPaymentAsync(eventId, orderId, amount, "approved", CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        return await api.WaitForOrderStateAsync(orderId, expectedEventCount, expectedStatus, CancellationToken);
    }
}
