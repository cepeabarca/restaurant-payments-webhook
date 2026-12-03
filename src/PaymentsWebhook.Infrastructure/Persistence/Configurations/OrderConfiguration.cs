using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentsWebhook.Domain.Orders;
using PaymentsWebhook.Infrastructure.Persistence.Seed;

namespace PaymentsWebhook.Infrastructure.Persistence.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id).ValueGeneratedNever();
        builder.Property(order => order.TotalAmount).HasPrecision(MoneyPrecision.Precision, MoneyPrecision.Scale);
        builder.Property(order => order.AmountPaid).HasPrecision(MoneyPrecision.Precision, MoneyPrecision.Scale);
        builder.Property(order => order.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(order => order.Version).IsConcurrencyToken();
        builder.Ignore(order => order.RemainingAmount);
        builder.HasData(SeedData.Orders);
    }
}
