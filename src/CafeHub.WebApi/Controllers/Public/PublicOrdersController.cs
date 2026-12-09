using CafeHub.Application.Features.Orders;
using CafeHub.Application.Features.Orders.Commands.CancelOrder;
using CafeHub.Application.Features.Orders.Commands.PlaceOrder;
using CafeHub.Application.Features.Orders.Commands.UpdateOrder;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeHub.WebApi.Controllers.Public;

[ApiController]
[Route("api/v1/public/sessions/current/orders")]
[AllowAnonymous]
public sealed class PublicOrdersController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<PlaceOrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<ActionResult<PlaceOrderResponse>> PlaceAsync(
        [FromHeader(Name = "X-Table-Session-Token")] string? sessionToken,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        [FromBody] PlaceOrderRequest request,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(
            new PlaceOrderCommand(sessionToken, idempotencyKey, request.CustomerLabel, request.Items),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPut("{orderId:guid}")]
    [ProducesResponseType<PlaceOrderResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<ActionResult<PlaceOrderResponse>> UpdateAsync(
        Guid orderId,
        [FromHeader(Name = "X-Table-Session-Token")] string? sessionToken,
        [FromBody] UpdateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(
            new UpdateOrderCommand(sessionToken, orderId, request.RowVersion, request.Items),
            cancellationToken);

        return Ok(response);
    }

    [HttpPost("{orderId:guid}/cancel")]
    [ProducesResponseType<PlaceOrderResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<ActionResult<PlaceOrderResponse>> CancelAsync(
        Guid orderId,
        [FromHeader(Name = "X-Table-Session-Token")] string? sessionToken,
        [FromBody] CancelOrderRequest request,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(
            new CancelOrderCommand(sessionToken, orderId, request.RowVersion, request.Reason),
            cancellationToken);

        return Ok(response);
    }
}

public sealed record PlaceOrderRequest(string? CustomerLabel, IReadOnlyList<PlaceOrderItemRequest> Items);
public sealed record UpdateOrderRequest(uint RowVersion, IReadOnlyList<PlaceOrderItemRequest> Items);
public sealed record CancelOrderRequest(uint RowVersion, string Reason);
