using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using PaymentsWebhook.Domain.Orders;
using PaymentsWebhook.Infrastructure.Persistence;

namespace PaymentsWebhook.TestSupport;

public abstract class PaymentsApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string WebhookSecret = "la-esquina-2026";

    private static int nextOrderId = 100_000;

    public virtual ValueTask InitializeAsync()
    {
        StartServer();
        return ValueTask.CompletedTask;
    }

    public PaymentsApiClient CreateAuthorizedClient()
    {
        var httpClient = CreateClient();
        httpClient.DefaultRequestHeaders.Add("X-Webhook-Secret", WebhookSecret);
        return new PaymentsApiClient(httpClient);
    }

    public async Task<int> CreateOrderAsync(decimal totalAmount, CancellationToken cancellationToken)
    {
        var order = Order.Create(Interlocked.Increment(ref nextOrderId), totalAmount);
        await using var scope = Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(cancellationToken);
        return order.Id;
    }

    public async Task<TResult> QueryDatabaseAsync<TResult>(Func<PaymentsDbContext, Task<TResult>> query)
    {
        await using var scope = Services.CreateAsyncScope();
        return await query(scope.ServiceProvider.GetRequiredService<PaymentsDbContext>());
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Webhook:Secret", WebhookSecret);
        builder.UseSetting("PaymentQueue:PollingIntervalInMilliseconds", "50");
        ConfigureDatabase(builder);
    }

    protected abstract void ConfigureDatabase(IWebHostBuilder builder);
}
