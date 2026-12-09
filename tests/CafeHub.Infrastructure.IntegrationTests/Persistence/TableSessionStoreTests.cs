using CafeHub.Application.Features.TableSessions;
using CafeHub.Domain.Sessions;
using CafeHub.Infrastructure.Persistence;
using CafeHub.Infrastructure.Security;
using DotNet.Testcontainers.Builders;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Testcontainers.PostgreSql;

namespace CafeHub.Infrastructure.IntegrationTests.Persistence;

public sealed class TableSessionStoreTests
{
    [Fact]
    public async Task GetOrOpenAsync_ShouldReuseSameSessionAndToken_ForSequentialJoins()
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

            await using (var setup = new CafeHubDbContext(options))
            {
                await setup.Database.MigrateAsync(cancellationToken);
            }

            var generator = new TableSessionTokenGenerator("integration-test-secret");

            TableSessionEntry first;
            await using (var dbContext = new CafeHubDbContext(options))
            {
                var store = new TableSessionStore(dbContext, generator);
                first = await store.GetOrOpenAsync("B01", DateTimeOffset.UtcNow, cancellationToken);
            }

            TableSessionEntry second;
            await using (var dbContext = new CafeHubDbContext(options))
            {
                var store = new TableSessionStore(dbContext, generator);
                second = await store.GetOrOpenAsync("B01", DateTimeOffset.UtcNow.AddMinutes(1), cancellationToken);
            }

            first.IsNewSession.ShouldBeTrue();
            second.IsNewSession.ShouldBeFalse();
            second.Session.Id.ShouldBe(first.Session.Id);
            second.SessionToken.ShouldBe(first.SessionToken);

            var rawToken = first.SessionToken;
            var hash = generator.Hash(rawToken);
            await using var verify = new CafeHubDbContext(options);
            var current = await verify.TableSessions.SingleAsync(cancellationToken);
            current.Status.ShouldBe(TableSessionStatus.Open);
            current.SessionTokenHash.ShouldBe(hash);
        }
    }
}
