using System.Net;
using Shouldly;

namespace CafeHub.WebApi.IntegrationTests;

public sealed class HostSmokeTests(CafeHubWebApplicationFactory factory)
    : IClassFixture<CafeHubWebApplicationFactory>
{
    [Fact]
    public async Task GetHealthLive_ShouldReturnHealthy()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health/live", cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync(cancellationToken)).ShouldBe("Healthy");
    }

    [Fact]
    public async Task GetUnknownRoute_ShouldReturnProblemDetails()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/no-such-route", cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        body.ShouldContain("traceId");
    }

    [Fact]
    public async Task GetHealthReady_ShouldReturnHealthy()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health/ready", cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
