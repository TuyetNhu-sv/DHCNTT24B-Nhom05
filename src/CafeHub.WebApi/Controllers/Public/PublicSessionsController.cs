using CafeHub.Application.Features.TableSessions.Queries.GetCurrentSession;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeHub.WebApi.Controllers.Public;

/// <summary>
/// Guest session state. Ownership is proven by the opaque token in
/// <c>X-Table-Session-Token</c>, not by an authenticated principal.
/// </summary>
[ApiController]
[Route("api/v1/public/sessions")]
[AllowAnonymous]
public sealed class PublicSessionsController(ISender sender) : ControllerBase
{
    [HttpGet("current")]
    [ProducesResponseType<CurrentSessionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<ActionResult<CurrentSessionResponse>> GetCurrentAsync(
        [FromHeader(Name = "X-Table-Session-Token")] string? sessionToken,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(
            new GetCurrentSessionQuery(sessionToken),
            cancellationToken);

        return Ok(response);
    }
}
