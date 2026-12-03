using Microsoft.EntityFrameworkCore;
using PaymentsWebhook.Application.Abstractions;
using PaymentsWebhook.Infrastructure.Persistence.Providers;

namespace PaymentsWebhook.Infrastructure.Persistence;

internal sealed class EfUnitOfWork(PaymentsDbContext dbContext, IUniqueConstraintViolationDetector violationDetector)
    : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException(exception);
        }
        catch (DbUpdateException exception) when (violationDetector.IsUniqueConstraintViolation(exception))
        {
            throw new DuplicateEntryException(exception);
        }
    }

    public void DiscardChanges() => dbContext.ChangeTracker.Clear();
}
