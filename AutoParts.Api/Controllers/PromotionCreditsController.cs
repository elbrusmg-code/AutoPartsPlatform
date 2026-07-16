using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Monetization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/promotions/credits")]
public class PromotionCreditsController : ControllerBase
{
    private readonly IMonetizationService _monetizationService;
    public PromotionCreditsController(IMonetizationService monetizationService) => _monetizationService = monetizationService;

    [HttpGet("me")]
    public async Task<IActionResult> GetMyCredits(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        return (await _monetizationService.GetMyPromotionCreditsAsync(userId.Value, cancellationToken)).ToActionResult(this);
    }
}
