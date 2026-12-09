using CafeHub.Application.Features.Menu.Queries.GetPublicMenu;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeHub.WebApi.Controllers.Public;

/// <summary>The public menu is anonymous and cached briefly by the Application pipeline.</summary>
[ApiController]
[Route("api/v1/public/menu")]
[AllowAnonymous]
public sealed class PublicMenuController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PublicMenuResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PublicMenuResponse>> GetAsync(CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetPublicMenuQuery(), cancellationToken);

        return Ok(response);
    }
}
