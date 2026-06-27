using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Localization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Route("api/localization")]
public class LocalizationController : ControllerBase
{
    private readonly ILocalizationService _localizationService;

    public LocalizationController(ILocalizationService localizationService)
    {
        _localizationService = localizationService;
    }

    [HttpGet("entity-translations")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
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
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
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

    [HttpGet("static-content/{code}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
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
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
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
}
