using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Listings.Dtos;
using AutoParts.Business.Features.Listings.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/listings")]
public class ListingsController : ControllerBase
{
    private readonly IListingService _listingService;

    public ListingsController(IListingService listingService)
    {
        _listingService = listingService;
    }

    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search(
        [FromQuery] ListingSearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _listingService.SearchAsync(request, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("latest")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLatest(
        [FromQuery] int take = 12,
        CancellationToken cancellationToken = default)
    {
        var result = await _listingService.GetLatestAsync(take, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("featured")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFeatured(
        [FromQuery] int take = 12,
        CancellationToken cancellationToken = default)
    {
        var result = await _listingService.GetFeaturedAsync(take, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("vip")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVip(
        [FromQuery] int take = 12,
        CancellationToken cancellationToken = default)
    {
        var result = await _listingService.GetVipAsync(take, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("premium")]
    public async Task<IActionResult> GetPremium([FromQuery] int take = 8, CancellationToken cancellationToken = default) =>
        (await _listingService.GetPremiumAsync(take, cancellationToken)).ToActionResult(this);

    [HttpGet("promoted-blocks")]
    public async Task<IActionResult> GetPromotedBlocks([FromQuery] int take = 8, CancellationToken cancellationToken = default) =>
        (await _listingService.GetPromotedBlocksAsync(take, cancellationToken)).ToActionResult(this);

    [HttpGet("{id:int}/related")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetRelated(
        int id,
        [FromQuery] int take = 6,
        CancellationToken cancellationToken = default)
    {
        var result = await _listingService.GetRelatedAsync(id, take, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}/same-seller")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetSameSeller(
        int id,
        [FromQuery] int take = 6,
        CancellationToken cancellationToken = default)
    {
        var result = await _listingService.GetSameSellerAsync(id, take, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost("guest")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateGuest(
        [FromBody] CreateListingRequest request,
        CancellationToken cancellationToken)
    {
        request ??= new CreateListingRequest();
        request.UserId = 0;
        request.SellerProfileId = null;

        var result = await _listingService.CreateGuestAsync(request, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDetail(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _listingService.GetDetailAsync(id, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("by-slug/{slug}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDetailBySlug(
        string slug,
        CancellationToken cancellationToken)
    {
        var result = await _listingService.GetDetailBySlugAsync(slug, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost("{id:int}/track-view")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> TrackView(
        int id,
        CancellationToken cancellationToken)
    {
        var request = new TrackListingViewRequest
        {
            ListingId = id,
            UserId = GetCurrentUserId(),
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            UserAgent = Request.Headers.UserAgent.ToString()
        };

        var result = await _listingService.TrackViewAsync(request, cancellationToken);
        return result.ToActionResult(this);
    }

    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
            User.FindFirstValue("sub");

        return int.TryParse(value, out var userId) ? userId : null;
    }
}
