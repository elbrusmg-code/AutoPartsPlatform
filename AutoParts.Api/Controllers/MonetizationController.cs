using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Monetization.Dtos;
using AutoParts.Business.Features.Monetization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Route("api/monetization")]
public class MonetizationController : ControllerBase
{
    private readonly IMonetizationService _monetizationService;

    public MonetizationController(IMonetizationService monetizationService)
    {
        _monetizationService = monetizationService;
    }

    [HttpGet("promotion-packages")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPromotionPackages(CancellationToken cancellationToken)
    {
        var result = await _monetizationService.GetPromotionPackagesAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("ad-placements")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAdPlacements(CancellationToken cancellationToken)
    {
        var result = await _monetizationService.GetAdPlacementsAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("payment-providers")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPaymentProviders(CancellationToken cancellationToken)
    {
        var result = await _monetizationService.GetPaymentProvidersAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost("listing-promotions")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateListingPromotion(
        [FromBody] CreateListingPromotionRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new CreateListingPromotionRequest();
        request.UserId = userId.Value;

        var result = await _monetizationService.CreateListingPromotionAsync(
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("seller-subscriptions")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateSellerSubscription(
        [FromBody] CreateSellerSubscriptionRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new CreateSellerSubscriptionRequest();
        request.UserId = userId.Value;

        var result = await _monetizationService.CreateSellerSubscriptionAsync(
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("ad-campaigns")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAdCampaign(
        [FromBody] CreateAdCampaignRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new CreateAdCampaignRequest();
        request.UserId = userId.Value;

        var result = await _monetizationService.CreateAdCampaignAsync(
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }
}
