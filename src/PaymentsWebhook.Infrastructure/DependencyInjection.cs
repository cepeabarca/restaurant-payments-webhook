using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PaymentsWebhook.Application.Abstractions;
using PaymentsWebhook.Infrastructure.Persistence;
using PaymentsWebhook.Infrastructure.Persistence.Providers;
using PaymentsWebhook.Infrastructure.Persistence.Readers;
using PaymentsWebhook.Infrastructure.Persistence.Repositories;

namespace PaymentsWebhook.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DatabaseOptions>().Bind(configuration.GetSection(DatabaseOptions.SectionName));
        services.AddSingleton(CreatePersistenceProvider);
        services.AddSingleton<IUniqueConstraintViolationDetector>(sp => sp.GetRequiredService<IPersistenceProvider>());
        services.AddDbContext<PaymentsDbContext>((sp, options) =>
            sp.GetRequiredService<IPersistenceProvider>().Configure(options));
        AddRepositories(services);
        return services;
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ProcessedEventRepository>();
        services.AddScoped<IPaymentEventInbox>(sp => sp.GetRequiredService<ProcessedEventRepository>());
        services.AddScoped<IPendingPaymentEventQueue>(sp => sp.GetRequiredService<ProcessedEventRepository>());
        services.AddScoped<IOrderDetailsReader, OrderDetailsReader>();
    }

    private static IPersistenceProvider CreatePersistenceProvider(IServiceProvider serviceProvider)
    {
        var options = serviceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value;
        var connectionString = serviceProvider.GetRequiredService<IConfiguration>()
            .GetConnectionString(DatabaseOptions.ConnectionStringName);
        return PersistenceProviderCatalog.Create(options, connectionString);
    }
}
