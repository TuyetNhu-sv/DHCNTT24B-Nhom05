using CafeHub.Domain.Tables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CafeHub.Infrastructure.Persistence.Configurations;

/// <summary>QR table catalog. Codes are unique only among non-deleted tables.</summary>
internal sealed class DiningTableConfiguration : IEntityTypeConfiguration<DiningTable>
{
    public void Configure(EntityTypeBuilder<DiningTable> builder)
    {
        builder.ToTable("DiningTables");

        builder.HasKey(table => table.Id);

        builder.Property(table => table.Code)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(table => table.Name)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(table => table.Area)
            .HasMaxLength(64);

        builder.HasIndex(table => table.Code)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false")
            .HasDatabaseName("IX_DiningTables_Code_Active");
    }
}
