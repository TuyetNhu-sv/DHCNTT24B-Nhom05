using CafeHub.Domain.Sessions;
using CafeHub.Domain.Tables;
using CafeHub.Infrastructure.Persistence;
using DotNet.Testcontainers.Builders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Shouldly;
using Testcontainers.PostgreSql;

namespace CafeHub.Infrastructure.IntegrationTests.Persistence;

public sealed class CafeHubDbContextTests
{
    [Fact]
    public void Model_ShouldContainUs01EntitiesIndexesAndSeedData()
    {
        var options = new DbContextOptionsBuilder<CafeHubDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=cafehub_model_only;Username=cafehub;Password=cafehub")
            .Options;

        using var dbContext = new CafeHubDbContext(options);
        var model = dbContext.GetService<IDesignTimeModel>().Model;

        var entityNames = model.GetEntityTypes()
            .Select(entity => entity.ClrType.Name)
            .ToArray();

        entityNames.ShouldContain(nameof(DiningTable));
        entityNames.ShouldContain(nameof(TableSession));
        entityNames.ShouldContain("Category");
        entityNames.ShouldContain("MenuItem");
        entityNames.ShouldContain("MenuOptionGroup");
        entityNames.ShouldContain("MenuOption");

        var sessionEntity = model.FindEntityType(typeof(TableSession));
        sessionEntity.ShouldNotBeNull();
        sessionEntity.GetIndexes().ShouldContain(index =>
            index.GetDatabaseName() == "IX_TableSessions_TableId_Open"
            && index.IsUnique
            && index.GetFilter() == "\"Status\" = 'Open'");

        dbContext.Database.GetMigrations().ShouldContain(migration => migration.EndsWith("_InitialCreate"));

        model.FindEntityType(typeof(DiningTable))!
            .GetSeedData()
            .Count()
            .ShouldBe(10);
    }

    [Fact]
    public async Task Database_ShouldApplyInitialMigration_WhenPostgresContainerIsAvailable()
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        PostgreSqlContainer container;
        try
        {
            container = new PostgreSqlBuilder("postgres:17-alpine").Build();
        }
        catch (DockerUnavailableException)
        {
            Assert.Skip("Docker daemon is not running, so the PostgreSQL integration test was skipped.");
            return;
        }

        await using (container)
        {
            try
            {
                await container.StartAsync(cancellationToken);
            }
            catch (DockerUnavailableException)
            {
                Assert.Skip("Docker daemon is not running, so the PostgreSQL integration test was skipped.");
                return;
            }

            var options = new DbContextOptionsBuilder<CafeHubDbContext>()
                .UseNpgsql(container.GetConnectionString())
                .Options;

            await using var dbContext = new CafeHubDbContext(options);

            (await dbContext.Database.CanConnectAsync(cancellationToken)).ShouldBeTrue();
            await dbContext.Database.MigrateAsync(cancellationToken);

            (await dbContext.DiningTables.CountAsync(cancellationToken)).ShouldBe(10);
            (await dbContext.MenuItems.CountAsync(cancellationToken)).ShouldBe(6);

            var openSessionIndex = await dbContext.Database
                .SqlQueryRaw<string>(
                    "SELECT indexname FROM pg_indexes " +
                    "WHERE tablename = 'TableSessions' AND indexname = 'IX_TableSessions_TableId_Open'")
                .ToListAsync(cancellationToken);
            openSessionIndex.Count.ShouldBe(1);
        }
    }
}
