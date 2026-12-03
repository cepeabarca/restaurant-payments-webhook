namespace PaymentsWebhook.Infrastructure.Persistence.Providers;

internal static class PersistenceProviderCatalog
{
    private static readonly IReadOnlyDictionary<string, Func<DatabaseOptions, string?, IPersistenceProvider>> Factories =
        new Dictionary<string, Func<DatabaseOptions, string?, IPersistenceProvider>>(StringComparer.OrdinalIgnoreCase)
        {
            [PersistenceProviderNames.Postgres] = (_, connectionString) =>
                new PostgresPersistenceProvider(RequireConnectionString(connectionString)),
            [PersistenceProviderNames.InMemory] = (options, _) =>
                new InMemoryPersistenceProvider(options.InMemoryDatabaseName),
        };

    public static IPersistenceProvider Create(DatabaseOptions options, string? connectionString)
    {
        if (!Factories.TryGetValue(options.Provider, out var createProvider))
        {
            throw new InvalidOperationException(
                $"Unsupported database provider '{options.Provider}'. Supported: {string.Join(", ", Factories.Keys)}.");
        }

        return createProvider(options, connectionString);
    }

    private static string RequireConnectionString(string? connectionString) =>
        string.IsNullOrWhiteSpace(connectionString)
            ? throw new InvalidOperationException(
                $"Connection string '{DatabaseOptions.ConnectionStringName}' is required for the Postgres provider.")
            : connectionString;
}
