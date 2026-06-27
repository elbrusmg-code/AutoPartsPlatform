using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Listings.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/listings")]
public class ListingFavoritesController : ControllerBase
{
    private readonly IListingService _listingService;

    public ListingFavoritesController(IListingService listingService)
    {
        _listingService = listingService;
    }

    [HttpPost("{id:int}/favorite")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddFavorite(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _listingService.AddFavoriteAsync(id, userId.Value, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpDelete("{id:int}/favorite")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RemoveFavorite(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _listingService.RemoveFavoriteAsync(id, userId.Value, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}/favorite")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> IsFavorite(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _listingService.IsFavoriteAsync(id, userId.Value, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("favorites/my")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMyFavorites(
        [FromQuery] int take = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _listingService.GetUserFavoritesAsync(
            userId.Value,
            take,
            cancellationToken);

        return result.ToActionResult(this);
    }
}
