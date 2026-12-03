using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PaymentsWebhook.Domain.Orders;
using PaymentsWebhook.Domain.Payments;
using PaymentsWebhook.TestSupport;
using Shouldly;

namespace PaymentsWebhook.IntegrationTests;

public sealed class PostgresPaymentFlowTests(PostgresApiFactory factory)
{
    private readonly PaymentsApiClient api = factory.CreateAuthorizedClient();

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Approved_payment_is_persisted_and_processed_atomically()
    {
        var orderId = await factory.CreateOrderAsync(500m, CancellationToken);

        var response = await api.PostPaymentAsync("evt_001", orderId, 200.00m, "approved", CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        var order = await api.WaitForProcessedEventsAsync(orderId, expectedEventCount: 1, CancellationToken);
        order.AmountPaid.ShouldBe(200.00m);
        order.Status.ShouldBe("partiallyPaid");
        var stored = await factory.QueryDatabaseAsync(db => db.Orders.AsNoTracking().SingleAsync(o => o.Id == orderId));
        stored.Version.ShouldBe(1);
    }

    [Fact]
    public async Task Rejected_payment_is_stored_as_processed_without_touching_the_order()
    {
        var orderId = await factory.CreateOrderAsync(500m, CancellationToken);

        await api.PostPaymentAsync("evt_rejected", orderId, 200m, "rejected", CancellationToken);

        var order = await api.WaitForProcessedEventsAsync(orderId, expectedEventCount: 1, CancellationToken);
        order.AmountPaid.ShouldBe(0m);
        order.Status.ShouldBe("pending");
        var storedEvent = await factory.QueryDatabaseAsync(db => db.ProcessedEvents.AsNoTracking().SingleAsync(e => e.OrderId == orderId));
        storedEvent.PaymentStatus.ShouldBe(PaymentStatus.Rejected);
        storedEvent.State.ShouldBe(ProcessingState.Processed);
    }

    [Fact]
    public async Task Concurrent_deliveries_of_the_same_event_are_stored_once()
    {
        var orderId = await factory.CreateOrderAsync(500m, CancellationToken);

        var responses = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ =>
            api.PostPaymentAsync("evt_storm", orderId, 100m, "approved", CancellationToken)));

        responses.Count(r => r.StatusCode == HttpStatusCode.Accepted).ShouldBe(1);
        responses.Count(r => r.StatusCode == HttpStatusCode.OK).ShouldBe(19);
        var order = await api.WaitForProcessedEventsAsync(orderId, expectedEventCount: 1, CancellationToken);
        order.AmountPaid.ShouldBe(100m);
    }

    [Fact]
    public async Task Concurrent_distinct_events_are_all_applied()
    {
        var orderId = await factory.CreateOrderAsync(100m, CancellationToken);

        var responses = await Task.WhenAll(Enumerable.Range(1, 10).Select(index =>
            api.PostPaymentAsync($"evt_split_{index}", orderId, 10m, "approved", CancellationToken)));

        responses.ShouldAllBe(r => r.StatusCode == HttpStatusCode.Accepted);
        var order = await api.WaitForProcessedEventsAsync(orderId, expectedEventCount: 10, CancellationToken);
        order.AmountPaid.ShouldBe(100m);
        order.Status.ShouldBe("paid");
    }

    [Fact]
    public async Task Stale_order_update_is_rejected_by_the_concurrency_token()
    {
        var orderId = await factory.CreateOrderAsync(100m, CancellationToken);
        await using var firstScope = factory.Services.CreateAsyncScope();
        await using var secondScope = factory.Services.CreateAsyncScope();
        var firstContext = firstScope.ServiceProvider.GetRequiredService<Infrastructure.Persistence.PaymentsDbContext>();
        var secondContext = secondScope.ServiceProvider.GetRequiredService<Infrastructure.Persistence.PaymentsDbContext>();
        var firstCopy = await firstContext.Orders.SingleAsync(o => o.Id == orderId, CancellationToken);
        var secondCopy = await secondContext.Orders.SingleAsync(o => o.Id == orderId, CancellationToken);

        firstCopy.RegisterApprovedPayment(PaymentAmount.From(10m));
        await firstContext.SaveChangesAsync(CancellationToken);
        secondCopy.RegisterApprovedPayment(PaymentAmount.From(10m));

        await Should.ThrowAsync<DbUpdateConcurrencyException>(() => secondContext.SaveChangesAsync(CancellationToken));
        var stored = await factory.QueryDatabaseAsync(db => db.Orders.AsNoTracking().SingleAsync(o => o.Id == orderId));
        stored.AmountPaid.ShouldBe(10m);
        stored.Status.ShouldBe(OrderStatus.PartiallyPaid);
    }
}
