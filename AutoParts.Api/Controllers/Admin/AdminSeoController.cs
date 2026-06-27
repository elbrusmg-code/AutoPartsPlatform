using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Localization.Dtos;
using AutoParts.Business.Features.Localization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin/seo")]
public class AdminSeoController : ControllerBase
{
    private readonly ILocalizationService _localizationService;

    public AdminSeoController(ILocalizationService localizationService)
    {
        _localizationService = localizationService;
    }

    [HttpGet("metadata")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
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

    [HttpPost("metadata")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SaveMetadata(
        [FromBody] SaveSeoMetadataRequest request,
        CancellationToken cancellationToken)
    {
        request ??= new SaveSeoMetadataRequest();

        var result = await _localizationService.SaveSeoMetadataAsync(
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }
}
