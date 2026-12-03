using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PaymentsWebhook.Infrastructure.Persistence;

internal sealed class DesignTimePaymentsDbContextFactory : IDesignTimeDbContextFactory<PaymentsDbContext>
{
    private const string DesignTimeConnectionString =
        "Host=localhost;Port=5432;Database=payments;Username=payments;Password=payments";

    public PaymentsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PaymentsDbContext>().UseNpgsql(DesignTimeConnectionString).Options;
        return new PaymentsDbContext(options);
    }
}
