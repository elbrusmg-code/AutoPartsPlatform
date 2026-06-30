using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Catalog.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/catalog")]
public class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet("languages")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLanguages(CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetLanguagesAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("cities")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCities(CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetCitiesAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("seller-profile-types")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSellerProfileTypes(CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetSellerProfileTypesAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("currencies")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurrencies(CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetCurrenciesAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("brands")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBrands(CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetBrandsAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("brands/{brandId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetBrandDetail(
        int brandId,
        CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetBrandDetailAsync(brandId, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("brands/{brandId:int}/models")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetModelsByBrand(
        int brandId,
        CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetModelsByBrandAsync(brandId, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("models/{modelId:int}/generations")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetGenerationsByModel(
        int modelId,
        CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetGenerationsByModelAsync(modelId, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("models/{modelId:int}/body-codes")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBodyCodesByModel(
        int modelId,
        CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetBodyCodesByModelAsync(modelId, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("models/{modelId:int}/engine-codes")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEngineCodesByModel(
        int modelId,
        CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetEngineCodesByModelAsync(modelId, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("part-categories")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPartCategories(CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetPartCategoriesAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("part-categories/{categoryId:int}/sub-categories")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubCategoriesByCategory(
        int categoryId,
        CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetSubCategoriesByCategoryAsync(categoryId, cancellationToken);
        return result.ToActionResult(this);
    }
}
