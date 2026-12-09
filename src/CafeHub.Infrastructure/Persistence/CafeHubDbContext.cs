using CafeHub.Application.Common.Interfaces;
using CafeHub.Domain.Menu;
using CafeHub.Domain.Orders;
using CafeHub.Domain.Sessions;
using CafeHub.Domain.Tables;
using CafeHub.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace CafeHub.Infrastructure.Persistence;

/// <summary>
/// EF Core unit of persistence. Entity configurations live in
/// <c>Persistence/Configurations</c> and are applied from this assembly; no EF attributes
/// are allowed on Domain types.
/// </summary>
public sealed class CafeHubDbContext(DbContextOptions<CafeHubDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<DiningTable> DiningTables => Set<DiningTable>();

    public DbSet<TableSession> TableSessions => Set<TableSession>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<MenuItem> MenuItems => Set<MenuItem>();

    public DbSet<MenuOptionGroup> MenuOptionGroups => Set<MenuOptionGroup>();

    public DbSet<MenuOption> MenuOptions => Set<MenuOption>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<OrderItemModifier> OrderItemModifiers => Set<OrderItemModifier>();

    public DbSet<OrderNumberCounter> OrderNumberCounters => Set<OrderNumberCounter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CafeHubDbContext).Assembly);

        // Demo catalog until US-09 adds admin CRUD. Fixed identifiers keep migrations stable.
        modelBuilder.Entity<Category>().HasData(MenuSeedData.Categories);
        modelBuilder.Entity<MenuItem>().HasData(MenuSeedData.Items);
        modelBuilder.Entity<MenuOptionGroup>().HasData(MenuSeedData.Groups);
        modelBuilder.Entity<MenuOption>().HasData(MenuSeedData.Options);
        modelBuilder.Entity<DiningTable>().HasData(TableSeedData.Tables);

        base.OnModelCreating(modelBuilder);
    }

    IQueryable<TEntity> IApplicationDbContext.Query<TEntity>() => Set<TEntity>();

    void IApplicationDbContext.Add<TEntity>(TEntity entity) => Set<TEntity>().Add(entity);

    void IApplicationDbContext.Update<TEntity>(TEntity entity) => Set<TEntity>().Update(entity);

    void IApplicationDbContext.Remove<TEntity>(TEntity entity) => Set<TEntity>().Remove(entity);
}
