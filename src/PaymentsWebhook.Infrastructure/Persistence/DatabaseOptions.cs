namespace PaymentsWebhook.Infrastructure.Persistence;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    public const string ConnectionStringName = "Payments";

    public string Provider { get; init; } = PersistenceProviderNames.Postgres;

    public string InMemoryDatabaseName { get; init; } = "payments";
}

public static class PersistenceProviderNames
{
    public const string Postgres = "Postgres";

    public const string InMemory = "InMemory";
}
