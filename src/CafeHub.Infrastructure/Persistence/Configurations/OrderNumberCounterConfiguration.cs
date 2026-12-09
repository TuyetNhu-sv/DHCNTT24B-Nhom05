using CafeHub.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CafeHub.Infrastructure.Persistence.Configurations;

internal sealed class OrderNumberCounterConfiguration : IEntityTypeConfiguration<OrderNumberCounter>
{
    public void Configure(EntityTypeBuilder<OrderNumberCounter> builder)
    {
        builder.ToTable("OrderNumberCounters");
        builder.HasKey(x => x.DateKey);
        builder.Property(x => x.DateKey).HasMaxLength(16);
        builder.Property(x => x.LastValue).IsRequired();
    }
}
