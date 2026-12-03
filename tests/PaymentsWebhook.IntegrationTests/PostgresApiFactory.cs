using Microsoft.AspNetCore.Hosting;
using PaymentsWebhook.TestSupport;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(PaymentsWebhook.IntegrationTests.PostgresApiFactory))]

namespace PaymentsWebhook.IntegrationTests;

public sealed class PostgresApiFactory : PaymentsApiFactory
{
    private readonly PostgreSqlContainer container = new PostgreSqlBuilder("postgres:17-alpine")
        .WithDatabase("payments")
        .WithUsername("payments")
        .WithPassword("payments")
        .Build();

    public string ConnectionString => container.GetConnectionString();

    public override async ValueTask InitializeAsync()
    {
        await container.StartAsync(TestContext.Current.CancellationToken);
        await base.InitializeAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await container.DisposeAsync();
    }

    protected override void ConfigureDatabase(IWebHostBuilder builder)
    {
        builder.UseSetting("Database:Provider", "Postgres");
        builder.UseSetting("ConnectionStrings:Payments", ConnectionString);
    }
}
