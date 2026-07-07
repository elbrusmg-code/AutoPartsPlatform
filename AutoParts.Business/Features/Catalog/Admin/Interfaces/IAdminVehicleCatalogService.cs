using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Catalog.Admin.Dtos;

namespace AutoParts.Business.Features.Catalog.Admin.Interfaces;

public interface IAdminVehicleCatalogService
{
    Task<ServiceResult<List<AdminCarModelDto>>> GetCarModelsAsync(int? brandId, CancellationToken ct = default);
    Task<ServiceResult<AdminCarModelDto>> CreateCarModelAsync(SaveCatalogItemRequest request, CancellationToken ct = default);
    Task<ServiceResult<AdminCarModelDto>> UpdateCarModelAsync(int id, SaveCatalogItemRequest request, CancellationToken ct = default);
    Task<ServiceResult<AdminCarModelDto>> SetCarModelStatusAsync(int id, bool isActive, CancellationToken ct = default);

    Task<ServiceResult<List<AdminCarGenerationDto>>> GetCarGenerationsAsync(int? carModelId, CancellationToken ct = default);
    Task<ServiceResult<AdminCarGenerationDto>> CreateCarGenerationAsync(SaveCatalogItemRequest request, CancellationToken ct = default);
    Task<ServiceResult<AdminCarGenerationDto>> UpdateCarGenerationAsync(int id, SaveCatalogItemRequest request, CancellationToken ct = default);
    Task<ServiceResult<AdminCarGenerationDto>> SetCarGenerationStatusAsync(int id, bool isActive, CancellationToken ct = default);

    Task<ServiceResult<List<AdminEngineCodeDto>>> GetEngineCodesAsync(int? carModelId, int? carGenerationId, CancellationToken ct = default);
    Task<ServiceResult<AdminEngineCodeDto>> CreateEngineCodeAsync(SaveCatalogItemRequest request, CancellationToken ct = default);
    Task<ServiceResult<AdminEngineCodeDto>> UpdateEngineCodeAsync(int id, SaveCatalogItemRequest request, CancellationToken ct = default);
    Task<ServiceResult<AdminEngineCodeDto>> SetEngineCodeStatusAsync(int id, bool isActive, CancellationToken ct = default);

    Task<ServiceResult<List<AdminBodyCodeDto>>> GetBodyCodesAsync(int? carModelId, int? carGenerationId, CancellationToken ct = default);
    Task<ServiceResult<AdminBodyCodeDto>> CreateBodyCodeAsync(SaveCatalogItemRequest request, CancellationToken ct = default);
    Task<ServiceResult<AdminBodyCodeDto>> UpdateBodyCodeAsync(int id, SaveCatalogItemRequest request, CancellationToken ct = default);
    Task<ServiceResult<AdminBodyCodeDto>> SetBodyCodeStatusAsync(int id, bool isActive, CancellationToken ct = default);
}
