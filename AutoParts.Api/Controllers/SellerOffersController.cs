using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.PartRequests.Dtos;
using AutoParts.Business.Features.PartRequests.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/part-requests")]
public class SellerOffersController : ControllerBase
{
    private readonly IPartRequestService _partRequestService;

    public SellerOffersController(IPartRequestService partRequestService)
    {
        _partRequestService = partRequestService;
    }

    [HttpGet("{partRequestId:int}/offers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetOffersByRequest(
        int partRequestId,
        CancellationToken cancellationToken)
    {
        var result = await _partRequestService.GetOffersByRequestAsync(
            partRequestId,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("offers/{offerId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetOfferDetail(
        int offerId,
        CancellationToken cancellationToken)
    {
        var result = await _partRequestService.GetOfferDetailAsync(offerId, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost("{partRequestId:int}/offers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOffer(
        int partRequestId,
        [FromBody] CreateSellerOfferRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new CreateSellerOfferRequest();
        request.UserId = userId.Value;
        request.PartRequestId = partRequestId;

        var result = await _partRequestService.CreateOfferAsync(request, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPut("offers/{offerId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateOffer(
        int offerId,
        [FromBody] UpdateSellerOfferRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new UpdateSellerOfferRequest();
        request.UserId = userId.Value;

        var result = await _partRequestService.UpdateOfferAsync(
            offerId,
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPatch("offers/{offerId:int}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangeOfferStatus(
        int offerId,
        [FromBody] ChangeSellerOfferStatusRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new ChangeSellerOfferStatusRequest();
        request.UserId = userId.Value;

        var result = await _partRequestService.ChangeOfferStatusAsync(
            offerId,
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }
}
