using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Monetization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/promotions")]
public class PromotionsController : ControllerBase
{
    private readonly IMonetizationService _monetizationService;

    public PromotionsController(IMonetizationService monetizationService)
    {
        _monetizationService = monetizationService;
    }


    [HttpGet("packages")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPackages(CancellationToken cancellationToken)
    {
        var result = await _monetizationService.GetPromotionPackagesAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("packages/active")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetActivePackages(CancellationToken cancellationToken)
    {
        var result = await _monetizationService.GetPromotionPackagesAsync(cancellationToken);
        return result.ToActionResult(this);
    }
}
