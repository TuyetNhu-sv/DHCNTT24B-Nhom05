using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CafeHub.Infrastructure.Persistence;

/// <summary>
/// Design-time factory used by <c>dotnet ef</c>. The connection string can be overridden with
/// the <c>CAFEHUB_DB_CONNECTION</c> environment variable; the fallback matches docker-compose.
/// </summary>
public sealed class CafeHubDbContextFactory : IDesignTimeDbContextFactory<CafeHubDbContext>
{
    private const string DefaultConnectionString =
        "Host=localhost;Port=5432;Database=cafehub;Username=cafehub;Password=cafehub_dev";

    public CafeHubDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("CAFEHUB_DB_CONNECTION")
            ?? DefaultConnectionString;

        var options = new DbContextOptionsBuilder<CafeHubDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new CafeHubDbContext(options);
    }
}
