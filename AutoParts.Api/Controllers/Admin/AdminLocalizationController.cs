using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Localization.Dtos;
using AutoParts.Business.Features.Localization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin/localization")]
public class AdminLocalizationController : ControllerBase
{
    private readonly ILocalizationService _localizationService;

    public AdminLocalizationController(ILocalizationService localizationService)
    {
        _localizationService = localizationService;
    }

    [HttpGet("entity-translations")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetEntityTranslations(
        [FromQuery] string entityName,
        [FromQuery] int entityId,
        [FromQuery] int languageId,
        CancellationToken cancellationToken)
    {
        var result = await _localizationService.GetEntityTranslationsAsync(
            entityName,
            entityId,
            languageId,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("entity-translation")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetEntityTranslation(
        [FromQuery] string entityName,
        [FromQuery] int entityId,
        [FromQuery] string fieldName,
        [FromQuery] int languageId,
        CancellationToken cancellationToken)
    {
        var result = await _localizationService.GetEntityTranslationAsync(
            entityName,
            entityId,
            fieldName,
            languageId,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("entity-translations")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SaveEntityTranslation(
        [FromBody] SaveEntityTranslationRequest request,
        CancellationToken cancellationToken)
    {
        request ??= new SaveEntityTranslationRequest();

        var result = await _localizationService.SaveEntityTranslationAsync(
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpDelete("entity-translations")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteEntityTranslation(
        [FromQuery] string entityName,
        [FromQuery] int entityId,
        [FromQuery] string fieldName,
        [FromQuery] int languageId,
        CancellationToken cancellationToken)
    {
        var result = await _localizationService.DeleteEntityTranslationAsync(
            entityName,
            entityId,
            fieldName,
            languageId,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("static-content/{code}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetStaticContent(
        string code,
        CancellationToken cancellationToken)
    {
        var result = await _localizationService.GetStaticContentAsync(
            code,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("static-content/{staticContentId:int}/translation")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetStaticContentTranslation(
        int staticContentId,
        [FromQuery] int languageId,
        CancellationToken cancellationToken)
    {
        var result = await _localizationService.GetStaticContentTranslationAsync(
            staticContentId,
            languageId,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("static-content/translations")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SaveStaticContentTranslation(
        [FromBody] SaveStaticContentTranslationRequest request,
        CancellationToken cancellationToken)
    {
        request ??= new SaveStaticContentTranslationRequest();

        var result = await _localizationService.SaveStaticContentTranslationAsync(
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }
}
