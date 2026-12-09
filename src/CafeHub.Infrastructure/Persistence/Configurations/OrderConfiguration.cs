using CafeHub.Domain.Orders;
using CafeHub.Domain.Sessions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CafeHub.Infrastructure.Persistence.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrderNumber)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.CustomerLabel)
            .HasMaxLength(64);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(x => x.SubtotalAmount)
            .HasPrecision(18, 0);

        builder.Property(x => x.CancelReason)
            .HasMaxLength(300);

        builder.Property(x => x.IdempotencyKey)
            .HasMaxLength(128);

        builder.Property(x => x.CreatedAtUtc).IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion()
            .HasColumnName("xmin")
            .HasColumnType("xid");

        builder.HasOne<TableSession>()
            .WithMany()
            .HasForeignKey(x => x.TableSessionId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Orders_TableSessions_TableSessionId");

        builder.HasMany(x => x.Items)
            .WithOne()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_OrderItems_Orders_OrderId");

        builder.Navigation(x => x.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new { x.TableSessionId, x.CreatedAtUtc })
            .HasDatabaseName("IX_Orders_TableSessionId_CreatedAtUtc");

        builder.HasIndex(x => new { x.TableSessionId, x.Status })
            .HasDatabaseName("IX_Orders_TableSessionId_Status");

        builder.HasIndex(x => new { x.Status, x.CreatedAtUtc })
            .HasDatabaseName("IX_Orders_Status_CreatedAtUtc");

        builder.HasIndex(x => x.OrderNumber)
            .IsUnique()
            .HasDatabaseName("IX_Orders_OrderNumber");

        builder.HasIndex(x => new { x.TableSessionId, x.IdempotencyKey })
            .IsUnique()
            .HasFilter("\"IdempotencyKey\" IS NOT NULL")
            .HasDatabaseName("IX_Orders_TableSessionId_IdempotencyKey");
    }
}
