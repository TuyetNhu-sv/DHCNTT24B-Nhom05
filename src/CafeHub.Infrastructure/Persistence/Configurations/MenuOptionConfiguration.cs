using CafeHub.Domain.Menu;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CafeHub.Infrastructure.Persistence.Configurations;

internal sealed class MenuOptionConfiguration : IEntityTypeConfiguration<MenuOption>
{
    public void Configure(EntityTypeBuilder<MenuOption> builder)
    {
        builder.ToTable("MenuOptions");

        builder.HasKey(option => option.Id);

        builder.Property(option => option.Name)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(option => option.PriceDelta)
            .HasPrecision(18, 0);

        builder.HasIndex(option => option.GroupId)
            .HasDatabaseName("IX_MenuOptions_GroupId");
    }
}
