using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace CafeHub.WebApi.IntegrationTests;

/// <summary>
/// Boots the real WebApi pipeline with the Testing environment. The connection string points
/// at an unreachable host on purpose: scaffolding tests must not touch a database.
/// </summary>
public sealed class CafeHubWebApplicationFactory : WebApplicationFactory<Program>
{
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
                });
        });
    }
}
