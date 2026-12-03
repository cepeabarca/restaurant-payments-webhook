using Microsoft.EntityFrameworkCore;

namespace PaymentsWebhook.Infrastructure.Persistence.Providers;

public interface IUniqueConstraintViolationDetector
{
    bool IsUniqueConstraintViolation(DbUpdateException exception);
}

public interface IPersistenceProvider : IUniqueConstraintViolationDetector
{
    void Configure(DbContextOptionsBuilder optionsBuilder);

    Task InitializeAsync(PaymentsDbContext dbContext, CancellationToken cancellationToken);
}
