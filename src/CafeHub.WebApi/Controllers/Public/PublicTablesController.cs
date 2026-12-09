using CafeHub.Application.Features.TableSessions.Commands.EnterTableSession;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CafeHub.WebApi.Controllers.Public;

/// <summary>
/// Public table entry. Scanning a QR code sends the printed table code; the guest receives the
/// opaque session token used by every later guest call.
/// </summary>
[ApiController]
[Route("api/v1/public/tables")]
[AllowAnonymous]
public sealed class PublicTablesController(ISender sender) : ControllerBase
{
    [HttpPost("{tableCode}/enter")]
    [EnableRateLimiting("public")]
    [ProducesResponseType<EnterTableSessionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<EnterTableSessionResponse>> EnterAsync(
        string tableCode,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(
            new EnterTableSessionCommand(tableCode),
            cancellationToken);

        return Ok(response);
    }
}
