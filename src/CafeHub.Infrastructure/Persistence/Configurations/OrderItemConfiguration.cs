using CafeHub.Domain.Menu;
using CafeHub.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CafeHub.Infrastructure.Persistence.Configurations;

internal sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ItemNameSnapshot)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(x => x.BasePriceSnapshot).HasPrecision(18, 0);
        builder.Property(x => x.UnitTotalPrice).HasPrecision(18, 0);
        builder.Property(x => x.LineTotalAmount).HasPrecision(18, 0);
        builder.Property(x => x.SugarLevelSnapshot).HasMaxLength(32);
        builder.Property(x => x.IceLevelSnapshot).HasMaxLength(32);
        builder.Property(x => x.Note).HasMaxLength(300);

        // History must survive menu edits/deletes: no cascade from MenuItems.
        builder.HasOne<MenuItem>()
            .WithMany()
            .HasForeignKey(x => x.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_OrderItems_MenuItems_MenuItemId");

        builder.HasMany(x => x.Modifiers)
            .WithOne()
            .HasForeignKey(x => x.OrderItemId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_OrderItemModifiers_OrderItems_OrderItemId");

        builder.Navigation(x => x.Modifiers)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_OrderItems_Quantity_Positive", "\"Quantity\" > 0");
            t.HasCheckConstraint("CK_OrderItems_BasePrice_NonNegative", "\"BasePriceSnapshot\" >= 0");
        });
    }
}
