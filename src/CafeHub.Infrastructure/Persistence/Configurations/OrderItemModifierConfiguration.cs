using CafeHub.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CafeHub.Infrastructure.Persistence.Configurations;

internal sealed class OrderItemModifierConfiguration : IEntityTypeConfiguration<OrderItemModifier>
{
    public void Configure(EntityTypeBuilder<OrderItemModifier> builder)
    {
        builder.ToTable("OrderItemModifiers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ModifierType)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(x => x.OptionNameSnapshot)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(x => x.PriceDeltaSnapshot)
            .HasPrecision(18, 0);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_OrderItemModifiers_Quantity_Positive", "\"Quantity\" > 0");
            t.HasCheckConstraint("CK_OrderItemModifiers_PriceDelta_NonNegative", "\"PriceDeltaSnapshot\" >= 0");
        });
    }
}
