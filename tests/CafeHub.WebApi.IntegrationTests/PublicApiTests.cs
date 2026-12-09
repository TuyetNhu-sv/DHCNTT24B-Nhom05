using System.Net;
using System.Net.Http.Json;
using CafeHub.Application.Common.Exceptions;
using CafeHub.Application.Features.Menu.Queries.GetPublicMenu;
using CafeHub.Application.Features.TableSessions.Commands.EnterTableSession;
using CafeHub.Domain.Sessions;
using Shouldly;

namespace CafeHub.WebApi.IntegrationTests;

public sealed class PublicApiTests(PublicApiWebApplicationFactory factory)
    : IClassFixture<PublicApiWebApplicationFactory>
{
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;

    [Fact]
    public async Task Enter_ShouldReturnSessionToken_WhenTableExists()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        factory.Store.Error = null;
        factory.Store.Entry = FakeTableSessionData.OpenEntry(Now);
        using var client = factory.CreateClient();

        var response = await client.PostAsync(
            "/api/v1/public/tables/b05/enter",
            content: null,
            cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<EnterTableSessionResponse>(cancellationToken);
        body.ShouldNotBeNull();
        body.SessionToken.ShouldBe("test-token");
        body.TableCode.ShouldBe("B05");
        body.TableName.ShouldBe("Bàn 05");
        body.IsNewSession.ShouldBeTrue();
    }

    [Fact]
    public async Task Enter_ShouldReturn404ProblemDetails_WhenTableIsUnknown()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        factory.Store.Entry = null;
        factory.Store.Error = new NotFoundException("table", "ZZZ");
        using var client = factory.CreateClient();

        var response = await client.PostAsync(
            "/api/v1/public/tables/ZZZ/enter",
            content: null,
            cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
        (await response.Content.ReadAsStringAsync(cancellationToken)).ShouldContain("table.not_found");
    }

    [Fact]
    public async Task GetCurrentSession_ShouldReturn400_WhenTokenHeaderIsMissing()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/public/sessions/current", cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        body.ShouldContain("validation.failed");
        body.ShouldContain("session.token.required");
    }

    [Fact]
    public async Task GetCurrentSession_ShouldReturn404_WhenTokenIsUnknown()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        factory.Reader.Snapshot = null;
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/public/sessions/current");
        request.Headers.Add("X-Table-Session-Token", "unknown-token");

        var response = await client.SendAsync(request, cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await response.Content.ReadAsStringAsync(cancellationToken)).ShouldContain("session.not_found");
    }

    [Fact]
    public async Task GetCurrentSession_ShouldReturn410_WhenSessionIsClosed()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        factory.Reader.Snapshot = FakeTableSessionData.Snapshot(
            TableSessionStatus.Closed,
            Now.AddHours(-1),
            Now.AddMinutes(-30));
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/public/sessions/current");
        request.Headers.Add("X-Table-Session-Token", "closed-token");

        var response = await client.SendAsync(request, cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Gone);
        (await response.Content.ReadAsStringAsync(cancellationToken)).ShouldContain("session.closed");
    }

    [Fact]
    public async Task GetCurrentSession_ShouldReturnSession_WhenTokenBelongsToOpenSession()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        factory.Reader.Snapshot = FakeTableSessionData.Snapshot(
            TableSessionStatus.Open,
            Now.AddMinutes(-5));
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/public/sessions/current");
        request.Headers.Add("X-Table-Session-Token", "open-token");

        var response = await client.SendAsync(request, cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        body.ShouldContain("\"tableCode\":\"B05\"");
        body.ShouldContain("\"status\":\"Open\"");
    }

    [Fact]
    public async Task GetMenu_ShouldReturnCategories_WhenMenuHasItems()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var categoryId = Guid.NewGuid();
        factory.MenuReader.Response = new PublicMenuResponse(
        [
            new MenuCategoryResponse(
                categoryId,
                "Cà phê",
                1,
                [
                    new MenuItemResponse(
                        Guid.NewGuid(),
                        "Cà phê Muối Huế",
                        "Phin Robusta + kem muối",
                        39_000m,
                        "/images/ca-phe-muoi.jpg",
                        true,
                        []),
                ]),
        ]);
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/public/menu", cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        body.ShouldContain("Cà phê Muối Huế");
        body.ShouldContain("39000");
    }
}
