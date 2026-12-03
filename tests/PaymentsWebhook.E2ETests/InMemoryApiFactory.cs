using Microsoft.AspNetCore.Hosting;
using PaymentsWebhook.TestSupport;

[assembly: AssemblyFixture(typeof(PaymentsWebhook.E2ETests.InMemoryApiFactory))]

namespace PaymentsWebhook.E2ETests;

public sealed class InMemoryApiFactory : PaymentsApiFactory
{
    private readonly string databaseName = $"payments-e2e-{Guid.NewGuid():N}";

    protected override void ConfigureDatabase(IWebHostBuilder builder)
    {
        builder.UseSetting("Database:Provider", "InMemory");
        builder.UseSetting("Database:InMemoryDatabaseName", databaseName);
    }
}
