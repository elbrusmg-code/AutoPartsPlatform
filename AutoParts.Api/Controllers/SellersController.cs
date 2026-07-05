using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Sellers.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Route("api/sellers")]
public class SellersController : ControllerBase
{
    private readonly ISellerService _sellerService;

    public SellersController(ISellerService sellerService)
    {
        _sellerService = sellerService;
    }

    [HttpGet("latest")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLatest(
        [FromQuery] int take = 12,
        CancellationToken cancellationToken = default)
    {
        var result = await _sellerService.GetLatestAsync(take, cancellationToken);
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
        var result = await _sellerService.GetDetailAsync(id, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("by-slug/{slug}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDetailBySlug(
        string slug,
        CancellationToken cancellationToken)
    {
        var result = await _sellerService.GetDetailBySlugAsync(slug, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("individual/{slug}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetIndividualSeller(
        string slug,
        CancellationToken cancellationToken)
    {
        var result = await _sellerService.GetIndividualSellerPublicAsync(slug, cancellationToken);
        return result.ToActionResult(this);
    }
}
