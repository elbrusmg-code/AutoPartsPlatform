using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Catalog.Admin.Dtos;
using AutoParts.Business.Features.Catalog.Admin.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin/catalog")]
public class AdminCatalogController : ControllerBase
{
    private readonly IAdminCatalogService _service;
    private readonly IAdminVehicleCatalogService _vehicle;

    public AdminCatalogController(IAdminCatalogService service, IAdminVehicleCatalogService vehicle)
    {
        _service = service;
        _vehicle = vehicle;
    }

    // Part Categories
    [HttpGet("part-categories")]
    public async Task<IActionResult> GetPartCategories(CancellationToken ct) =>
        (await _service.GetPartCategoriesAsync(ct)).ToActionResult(this);

    [HttpPost("part-categories")]
    public async Task<IActionResult> CreatePartCategory([FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _service.CreatePartCategoryAsync(request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);

    [HttpPut("part-categories/{id:int}")]
    public async Task<IActionResult> UpdatePartCategory(int id, [FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _service.UpdatePartCategoryAsync(id, request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);

    [HttpPatch("part-categories/{id:int}/status")]
    public async Task<IActionResult> SetPartCategoryStatus(int id, [FromBody] UpdateCatalogItemStatusRequest request, CancellationToken ct) =>
        (await _service.SetPartCategoryStatusAsync(id, request?.IsActive ?? false, ct)).ToActionResult(this);

    // Part SubCategories
    [HttpGet("part-subcategories")]
    public async Task<IActionResult> GetPartSubCategories([FromQuery] int? partCategoryId, CancellationToken ct) =>
        (await _service.GetPartSubCategoriesAsync(partCategoryId, ct)).ToActionResult(this);

    [HttpPost("part-subcategories")]
    public async Task<IActionResult> CreatePartSubCategory([FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _service.CreatePartSubCategoryAsync(request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);

    [HttpPut("part-subcategories/{id:int}")]
    public async Task<IActionResult> UpdatePartSubCategory(int id, [FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _service.UpdatePartSubCategoryAsync(id, request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);

    [HttpPatch("part-subcategories/{id:int}/status")]
    public async Task<IActionResult> SetPartSubCategoryStatus(int id, [FromBody] UpdateCatalogItemStatusRequest request, CancellationToken ct) =>
        (await _service.SetPartSubCategoryStatusAsync(id, request?.IsActive ?? false, ct)).ToActionResult(this);

    // Brands
    [HttpGet("brands")]
    public async Task<IActionResult> GetBrands(CancellationToken ct) =>
        (await _service.GetBrandsAsync(ct)).ToActionResult(this);

    [HttpPost("brands")]
    public async Task<IActionResult> CreateBrand([FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _service.CreateBrandAsync(request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);

    [HttpPut("brands/{id:int}")]
    public async Task<IActionResult> UpdateBrand(int id, [FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _service.UpdateBrandAsync(id, request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);

    [HttpPatch("brands/{id:int}/status")]
    public async Task<IActionResult> SetBrandStatus(int id, [FromBody] UpdateCatalogItemStatusRequest request, CancellationToken ct) =>
        (await _service.SetBrandStatusAsync(id, request?.IsActive ?? false, ct)).ToActionResult(this);

    // Cities
    [HttpGet("cities")]
    public async Task<IActionResult> GetCities(CancellationToken ct) =>
        (await _service.GetCitiesAsync(ct)).ToActionResult(this);

    [HttpPost("cities")]
    public async Task<IActionResult> CreateCity([FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _service.CreateCityAsync(request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);

    [HttpPut("cities/{id:int}")]
    public async Task<IActionResult> UpdateCity(int id, [FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _service.UpdateCityAsync(id, request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);

    [HttpPatch("cities/{id:int}/status")]
    public async Task<IActionResult> SetCityStatus(int id, [FromBody] UpdateCatalogItemStatusRequest request, CancellationToken ct) =>
        (await _service.SetCityStatusAsync(id, request?.IsActive ?? false, ct)).ToActionResult(this);

    // Car Models
    [HttpGet("car-models")]
    public async Task<IActionResult> GetCarModels([FromQuery] int? brandId, CancellationToken ct) =>
        (await _vehicle.GetCarModelsAsync(brandId, ct)).ToActionResult(this);
    [HttpPost("car-models")]
    public async Task<IActionResult> CreateCarModel([FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _vehicle.CreateCarModelAsync(request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);
    [HttpPut("car-models/{id:int}")]
    public async Task<IActionResult> UpdateCarModel(int id, [FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _vehicle.UpdateCarModelAsync(id, request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);
    [HttpPatch("car-models/{id:int}/status")]
    public async Task<IActionResult> SetCarModelStatus(int id, [FromBody] UpdateCatalogItemStatusRequest request, CancellationToken ct) =>
        (await _vehicle.SetCarModelStatusAsync(id, request?.IsActive ?? false, ct)).ToActionResult(this);

    // Car Generations
    [HttpGet("car-generations")]
    public async Task<IActionResult> GetCarGenerations([FromQuery] int? carModelId, CancellationToken ct) =>
        (await _vehicle.GetCarGenerationsAsync(carModelId, ct)).ToActionResult(this);
    [HttpPost("car-generations")]
    public async Task<IActionResult> CreateCarGeneration([FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _vehicle.CreateCarGenerationAsync(request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);
    [HttpPut("car-generations/{id:int}")]
    public async Task<IActionResult> UpdateCarGeneration(int id, [FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _vehicle.UpdateCarGenerationAsync(id, request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);
    [HttpPatch("car-generations/{id:int}/status")]
    public async Task<IActionResult> SetCarGenerationStatus(int id, [FromBody] UpdateCatalogItemStatusRequest request, CancellationToken ct) =>
        (await _vehicle.SetCarGenerationStatusAsync(id, request?.IsActive ?? false, ct)).ToActionResult(this);

    // Engine Codes
    [HttpGet("engine-codes")]
    public async Task<IActionResult> GetEngineCodes([FromQuery] int? carModelId, [FromQuery] int? carGenerationId, CancellationToken ct) =>
        (await _vehicle.GetEngineCodesAsync(carModelId, carGenerationId, ct)).ToActionResult(this);
    [HttpPost("engine-codes")]
    public async Task<IActionResult> CreateEngineCode([FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _vehicle.CreateEngineCodeAsync(request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);
    [HttpPut("engine-codes/{id:int}")]
    public async Task<IActionResult> UpdateEngineCode(int id, [FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _vehicle.UpdateEngineCodeAsync(id, request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);
    [HttpPatch("engine-codes/{id:int}/status")]
    public async Task<IActionResult> SetEngineCodeStatus(int id, [FromBody] UpdateCatalogItemStatusRequest request, CancellationToken ct) =>
        (await _vehicle.SetEngineCodeStatusAsync(id, request?.IsActive ?? false, ct)).ToActionResult(this);

    // Body Codes
    [HttpGet("body-codes")]
    public async Task<IActionResult> GetBodyCodes([FromQuery] int? carModelId, [FromQuery] int? carGenerationId, CancellationToken ct) =>
        (await _vehicle.GetBodyCodesAsync(carModelId, carGenerationId, ct)).ToActionResult(this);
    [HttpPost("body-codes")]
    public async Task<IActionResult> CreateBodyCode([FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _vehicle.CreateBodyCodeAsync(request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);
    [HttpPut("body-codes/{id:int}")]
    public async Task<IActionResult> UpdateBodyCode(int id, [FromBody] SaveCatalogItemRequest request, CancellationToken ct) =>
        (await _vehicle.UpdateBodyCodeAsync(id, request ?? new SaveCatalogItemRequest(), ct)).ToActionResult(this);
    [HttpPatch("body-codes/{id:int}/status")]
    public async Task<IActionResult> SetBodyCodeStatus(int id, [FromBody] UpdateCatalogItemStatusRequest request, CancellationToken ct) =>
        (await _vehicle.SetBodyCodeStatusAsync(id, request?.IsActive ?? false, ct)).ToActionResult(this);
}
