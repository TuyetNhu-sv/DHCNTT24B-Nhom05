using CafeHub.Domain.Menu;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CafeHub.Infrastructure.Persistence.Configurations;

internal sealed class MenuOptionGroupConfiguration : IEntityTypeConfiguration<MenuOptionGroup>
{
    public void Configure(EntityTypeBuilder<MenuOptionGroup> builder)
    {
        builder.ToTable("MenuOptionGroups");

        builder.HasKey(group => group.Id);

        builder.Property(group => group.Name)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(group => group.GroupType)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.HasMany(group => group.Options)
            .WithOne()
            .HasForeignKey(option => option.GroupId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_MenuOptions_MenuOptionGroups_GroupId");

        builder.Navigation(group => group.Options)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
