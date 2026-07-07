using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Catalog.Admin.Dtos;

namespace AutoParts.Business.Features.Catalog.Admin.Interfaces;

public interface IAdminCatalogService
{
    Task<ServiceResult<List<AdminPartCategoryDto>>> GetPartCategoriesAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminPartCategoryDto>> CreatePartCategoryAsync(SaveCatalogItemRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminPartCategoryDto>> UpdatePartCategoryAsync(int id, SaveCatalogItemRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminPartCategoryDto>> SetPartCategoryStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default);

    Task<ServiceResult<List<AdminPartSubCategoryDto>>> GetPartSubCategoriesAsync(int? partCategoryId, CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminPartSubCategoryDto>> CreatePartSubCategoryAsync(SaveCatalogItemRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminPartSubCategoryDto>> UpdatePartSubCategoryAsync(int id, SaveCatalogItemRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminPartSubCategoryDto>> SetPartSubCategoryStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default);

    Task<ServiceResult<List<AdminBrandDto>>> GetBrandsAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminBrandDto>> CreateBrandAsync(SaveCatalogItemRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminBrandDto>> UpdateBrandAsync(int id, SaveCatalogItemRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminBrandDto>> SetBrandStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default);

    Task<ServiceResult<List<AdminCityDto>>> GetCitiesAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminCityDto>> CreateCityAsync(SaveCatalogItemRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminCityDto>> UpdateCityAsync(int id, SaveCatalogItemRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminCityDto>> SetCityStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}
