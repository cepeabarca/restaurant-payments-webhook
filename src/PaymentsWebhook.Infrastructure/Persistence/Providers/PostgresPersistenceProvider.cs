using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace PaymentsWebhook.Infrastructure.Persistence.Providers;

internal sealed class PostgresPersistenceProvider(string connectionString) : IPersistenceProvider
{
    public void Configure(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseNpgsql(connectionString);

    public Task InitializeAsync(PaymentsDbContext dbContext, CancellationToken cancellationToken) =>
        dbContext.Database.MigrateAsync(cancellationToken);

    public bool IsUniqueConstraintViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
