using CafeHub.Domain.Sessions;
using CafeHub.Domain.Tables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CafeHub.Infrastructure.Persistence.Configurations;

/// <summary>
/// Guest table sessions. The filtered unique index is the concurrency guard that keeps at most
/// one open session per table when two phones scan the same QR at the same time.
/// </summary>
internal sealed class TableSessionConfiguration : IEntityTypeConfiguration<TableSession>
{
    public const string OpenSessionIndexName = "IX_TableSessions_TableId_Open";

    public void Configure(EntityTypeBuilder<TableSession> builder)
    {
        builder.ToTable("TableSessions");

        builder.HasKey(session => session.Id);

        builder.Property(session => session.SessionTokenHash)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(session => session.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(session => session.OpenedAtUtc)
            .IsRequired();

        // PostgreSQL's xmin system column is the row version. EF Core includes it in UPDATE
        // statements and raises a concurrency exception when another request changed the row.
        builder.Property(session => session.RowVersion)
            .IsRowVersion()
            .HasColumnName("xmin")
            .HasColumnType("xid");

        builder.HasOne<DiningTable>()
            .WithMany()
            .HasForeignKey(session => session.TableId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_TableSessions_DiningTables_TableId");

        builder.HasIndex(session => session.SessionTokenHash)
            .HasDatabaseName("IX_TableSessions_SessionTokenHash");

        builder.HasIndex(session => session.TableId)
            .IsUnique()
            .HasFilter("\"Status\" = 'Open'")
            .HasDatabaseName(OpenSessionIndexName);
    }
}
