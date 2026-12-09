using CafeHub.Domain.Menu;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CafeHub.Infrastructure.Persistence.Configurations;

/// <summary>
/// Menu item aggregate root. Prices are whole Vietnamese dong, matching <c>decimal(18,0)</c>
/// from the data design. Option groups are loaded explicitly by the read model.
/// </summary>
internal sealed class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.ToTable("MenuItems");

        builder.HasKey(item => item.Id);

        builder.Property(item => item.Name)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(item => item.Description)
            .HasMaxLength(512);

        builder.Property(item => item.ImageUrl)
            .HasMaxLength(512);

        builder.Property(item => item.BasePrice)
            .HasPrecision(18, 0);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(item => item.CategoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_MenuItems_Categories_CategoryId");

        builder.HasMany(item => item.OptionGroups)
            .WithOne()
            .HasForeignKey(group => group.MenuItemId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_MenuOptionGroups_MenuItems_MenuItemId");

        builder.Navigation(item => item.OptionGroups)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(item => item.CategoryId)
            .HasDatabaseName("IX_MenuItems_CategoryId");
    }
}
