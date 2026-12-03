using Microsoft.Extensions.DependencyInjection;
using PaymentsWebhook.Infrastructure.Persistence.Providers;

namespace PaymentsWebhook.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider.GetRequiredService<IPersistenceProvider>();
        var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
        await provider.InitializeAsync(dbContext, cancellationToken);
    }
}
