using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.PartRequests.Dtos;
using AutoParts.Business.Features.PartRequests.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Route("api/part-requests")]
public class PartRequestsController : ControllerBase
{
    private readonly IPartRequestService _partRequestService;

    public PartRequestsController(IPartRequestService partRequestService)
    {
        _partRequestService = partRequestService;
    }

    [HttpGet("open")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOpenRequests(
        [FromQuery] int take = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _partRequestService.GetOpenRequestsAsync(take, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDetail(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _partRequestService.GetDetailAsync(id, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("my")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMyRequests(
        [FromQuery] int take = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _partRequestService.GetUserRequestsAsync(
            userId.Value,
            take,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreatePartRequestRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new CreatePartRequestRequest();
        request.UserId = userId.Value;

        var result = await _partRequestService.CreateAsync(request, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdatePartRequestRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new UpdatePartRequestRequest();
        request.UserId = userId.Value;

        var result = await _partRequestService.UpdateAsync(id, request, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _partRequestService.DeleteAsync(id, userId.Value, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangeStatus(
        int id,
        [FromBody] ChangePartRequestStatusRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new ChangePartRequestStatusRequest();
        request.UserId = userId.Value;

        var result = await _partRequestService.ChangeStatusAsync(id, request, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}/status-history")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetStatusHistory(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _partRequestService.GetStatusHistoryAsync(id, cancellationToken);
        return result.ToActionResult(this);
    }
}
