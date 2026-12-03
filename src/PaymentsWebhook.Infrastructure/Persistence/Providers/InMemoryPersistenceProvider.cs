using Microsoft.EntityFrameworkCore;

namespace PaymentsWebhook.Infrastructure.Persistence.Providers;

internal sealed class InMemoryPersistenceProvider(string databaseName) : IPersistenceProvider
{
    public void Configure(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseInMemoryDatabase(databaseName);

    public Task InitializeAsync(PaymentsDbContext dbContext, CancellationToken cancellationToken) =>
        dbContext.Database.EnsureCreatedAsync(cancellationToken);

    public bool IsUniqueConstraintViolation(DbUpdateException exception) => false;
}
