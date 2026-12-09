using CafeHub.Application.Common.Interfaces;
using CafeHub.Application.Features.Menu.Queries.GetPublicMenu;
using CafeHub.Application.Features.TableSessions;
using CafeHub.Domain.Sessions;
using CafeHub.Domain.Tables;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CafeHub.WebApi.IntegrationTests;

/// <summary>
/// Boots the real pipeline but swaps the database-backed ports for in-memory fakes, so endpoint
/// contracts (status codes, ProblemDetails) can be tested without a PostgreSQL container.
/// </summary>
public sealed class PublicApiWebApplicationFactory : WebApplicationFactory<Program>
{
    public FakeTableSessionStore Store { get; } = new();

    public FakeTableSessionReader Reader { get; } = new();

    public FakePublicMenuReader MenuReader { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Postgres"] =
                        "Host=localhost;Port=5432;Database=cafehub_tests;Username=cafehub;Password=cafehub_tests;Timeout=1",
                    ["Sessions:TokenSecret"] = "integration-test-secret",
                });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ITableSessionStore>();
            services.RemoveAll<ITableSessionReader>();
            services.RemoveAll<IPublicMenuReader>();
            services.RemoveAll<IUnitOfWork>();
            services.RemoveAll<IDomainEventDispatcher>();

            services.AddSingleton<ITableSessionStore>(Store);
            services.AddSingleton<ITableSessionReader>(Reader);
            services.AddSingleton<IPublicMenuReader>(MenuReader);
            services.AddSingleton<IUnitOfWork, PassThroughUnitOfWork>();
            services.AddSingleton<IDomainEventDispatcher, NoopDomainEventDispatcher>();
        });
    }
}

public sealed class FakeTableSessionStore : ITableSessionStore
{
    public TableSessionEntry? Entry { get; set; }

    public Exception? Error { get; set; }

    public Task<TableSessionEntry> GetOrOpenAsync(
        string tableCode,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default)
    {
        if (Error is not null)
        {
            throw Error;
        }

        return Task.FromResult(Entry ?? throw new InvalidOperationException("Configure Entry or Error first."));
    }
}

public sealed class FakeTableSessionReader : ITableSessionReader
{
    public TableSessionSnapshot? Snapshot { get; set; }

    public Task<TableSessionSnapshot?> FindByTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default) => Task.FromResult(Snapshot);
}

public sealed class FakePublicMenuReader : IPublicMenuReader
{
    public PublicMenuResponse Response { get; set; } = new([]);

    public Task<PublicMenuResponse> GetMenuAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(Response);
}

public sealed class PassThroughUnitOfWork : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);

    public Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default) => operation(cancellationToken);
}

public sealed class NoopDomainEventDispatcher : IDomainEventDispatcher
{
    public Task DispatchAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}

public static class FakeTableSessionData
{
    public static TableSessionEntry OpenEntry(DateTimeOffset openedAtUtc)
    {
        var table = new DiningTable("B05", "Bàn 05");
        var session = TableSession.Open(table.Id, "hash", openedAtUtc);
        return new TableSessionEntry(table, session, "test-token", true);
    }

    public static TableSessionSnapshot Snapshot(
        TableSessionStatus status,
        DateTimeOffset openedAtUtc,
        DateTimeOffset? closedAtUtc = null) =>
        new(Guid.NewGuid(), Guid.NewGuid(), "B05", "Bàn 05", status, openedAtUtc, closedAtUtc);
}
