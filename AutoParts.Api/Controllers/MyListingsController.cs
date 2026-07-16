using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Listings.Dtos;
using AutoParts.Business.Features.Listings.Interfaces;
using AutoParts.Business.Features.Monetization.Dtos;
using AutoParts.Business.Features.Monetization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/my/listings")]
public class MyListingsController : ControllerBase
{
    private readonly IListingService _listingService;
    private readonly IMonetizationService _monetizationService;

    public MyListingsController(
        IListingService listingService,
        IMonetizationService monetizationService)
    {
        _listingService = listingService;
        _monetizationService = monetizationService;
    }

    [HttpPost("{id:int}/manual-bump")]
    public async Task<IActionResult> ManualBump(int id, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        var result = await _monetizationService.ManualBumpListingAsync(id, userId.Value, idempotencyKey ?? string.Empty, cancellationToken);
        if (!result.Succeeded && result.Errors.Any(x => x.Contains("İrəli çəkmə haqqınız yoxdur", StringComparison.Ordinal)))
            return Conflict(new { message = result.Errors[0], errorCode = "insufficient_promotion_credits" });
        return result.ToActionResult(this);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMine(
        [FromQuery] int take = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _listingService.GetUserListingsAsync(
            userId.Value,
            take,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMineById(
        int id,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _listingService.GetUserListingDetailAsync(
            id,
            userId.Value,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateListingRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new CreateListingRequest();
        request.UserId = userId.Value;

        var result = await _listingService.CreateAsync(request, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateListingRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new UpdateListingRequest();
        request.UserId = userId.Value;

        var result = await _listingService.UpdateAsync(id, request, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpDelete("{id:int}")]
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

        var result = await _listingService.DeleteAsync(id, userId.Value, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangeStatus(
        int id,
        [FromBody] ChangeListingStatusRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new ChangeListingStatusRequest();
        request.UserId = userId.Value;

        var result = await _listingService.ChangeStatusAsync(id, request, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}/status-history")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetStatusHistory(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _listingService.GetStatusHistoryAsync(
            id,
            userId.Value,
            cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost("{id:int}/resubmit")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Resubmit(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _listingService.ResubmitAsync(
            id,
            userId.Value,
            cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost("{id:int}/promotions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePromotion(
        int id,
        [FromBody] CreateListingPromotionRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new CreateListingPromotionRequest();
        request.UserId = userId.Value;
        request.ListingId = id;

        var result = await _monetizationService.CreateListingPromotionAsync(
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }
}
