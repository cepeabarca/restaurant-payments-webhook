using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentsWebhook.Domain.Orders;
using PaymentsWebhook.Domain.Payments;
using PaymentsWebhook.Infrastructure.Persistence.Seed;

namespace PaymentsWebhook.Infrastructure.Persistence.Configurations;

internal sealed class ProcessedEventConfiguration : IEntityTypeConfiguration<ProcessedEvent>
{
    public void Configure(EntityTypeBuilder<ProcessedEvent> builder)
    {
        builder.ToTable("processed_events");
        builder.HasKey(processedEvent => new { processedEvent.EventId, processedEvent.OrderId });
        ConfigureValueObjects(builder);
        ConfigureEnums(builder);
        builder.Property(processedEvent => processedEvent.LastError).HasMaxLength(ProcessedEvent.MaxErrorLength);
        builder.Property(processedEvent => processedEvent.Version).IsConcurrencyToken();
        builder.Ignore(processedEvent => processedEvent.Key);
        builder.HasOne<Order>().WithMany().HasForeignKey(processedEvent => processedEvent.OrderId);
        builder.HasIndex(processedEvent => new { processedEvent.State, processedEvent.ReceivedAtUtc });
        builder.HasData(SeedData.ProcessedEvents);
    }

    private static void ConfigureValueObjects(EntityTypeBuilder<ProcessedEvent> builder)
    {
        builder.Property(processedEvent => processedEvent.EventId)
            .HasConversion(eventId => eventId.Value, value => EventId.From(value))
            .HasMaxLength(EventId.MaxLength);
        builder.Property(processedEvent => processedEvent.Amount)
            .HasConversion(amount => amount.Value, value => PaymentAmount.From(value))
            .HasPrecision(MoneyPrecision.Precision, MoneyPrecision.Scale);
    }

    private static void ConfigureEnums(EntityTypeBuilder<ProcessedEvent> builder)
    {
        builder.Property(processedEvent => processedEvent.PaymentStatus).HasConversion<string>().HasMaxLength(32);
        builder.Property(processedEvent => processedEvent.State).HasConversion<string>().HasMaxLength(32);
    }
}
