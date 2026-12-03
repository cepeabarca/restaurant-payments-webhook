using Microsoft.EntityFrameworkCore;
using PaymentsWebhook.Domain.Orders;
using PaymentsWebhook.Domain.Payments;
using Shouldly;

namespace PaymentsWebhook.IntegrationTests;

public sealed class MigrationTests(PostgresApiFactory factory)
{
    [Fact]
    public async Task Startup_applies_every_migration()
    {
        var pendingMigrations = await factory.QueryDatabaseAsync(db => db.Database.GetPendingMigrationsAsync());
        var appliedMigrations = await factory.QueryDatabaseAsync(db => db.Database.GetAppliedMigrationsAsync());

        pendingMigrations.ShouldBeEmpty();
        appliedMigrations.ShouldContain(migration => migration.EndsWith("_InitialCreate"));
    }

    [Fact]
    public async Task Migration_seeds_the_example_orders()
    {
        var order = await factory.QueryDatabaseAsync(db => db.Orders.AsNoTracking().SingleAsync(o => o.Id == 1045));

        order.TotalAmount.ShouldBe(300.00m);
        order.AmountPaid.ShouldBe(100.00m);
        order.Status.ShouldBe(OrderStatus.PartiallyPaid);
    }

    [Fact]
    public async Task Migration_seeds_the_example_processed_events()
    {
        var seededEvents = await factory.QueryDatabaseAsync(db => db.ProcessedEvents
            .AsNoTracking()
            .Where(e => e.OrderId == 1046)
            .ToListAsync());

        seededEvents.Select(e => e.PaymentStatus).ShouldBe([PaymentStatus.Approved, PaymentStatus.Rejected], ignoreOrder: true);
        seededEvents.ShouldAllBe(e => e.State == ProcessingState.Processed);
    }
}
