using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Localization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Route("api/seo")]
public class SeoController : ControllerBase
{
    private readonly ILocalizationService _localizationService;

    public SeoController(ILocalizationService localizationService)
    {
        _localizationService = localizationService;
    }

    [HttpGet("metadata")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMetadata(
        [FromQuery] string pageCode,
        [FromQuery] int? languageId,
        [FromQuery] string? entityName,
        [FromQuery] int? entityId,
        CancellationToken cancellationToken)
    {
        var result = await _localizationService.GetSeoMetadataAsync(
            pageCode,
            languageId,
            entityName,
            entityId,
            cancellationToken);

        return result.ToActionResult(this);
    }
}
