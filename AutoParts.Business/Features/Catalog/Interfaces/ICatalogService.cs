using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Catalog.Dtos;

namespace AutoParts.Business.Features.Catalog.Interfaces;

public interface ICatalogService
{
    Task<ServiceResult<List<CityDto>>> GetCitiesAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<List<SellerProfileTypeDto>>> GetSellerProfileTypesAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<List<CurrencyDto>>> GetCurrenciesAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<List<LanguageDto>>> GetLanguagesAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult<List<BrandDto>>> GetBrandsAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<BrandDto>> GetBrandDetailAsync(int brandId, CancellationToken cancellationToken = default);

    Task<ServiceResult<List<CarModelDto>>> GetModelsByBrandAsync(int brandId, CancellationToken cancellationToken = default);
    Task<ServiceResult<List<CarGenerationDto>>> GetGenerationsByModelAsync(int carModelId, CancellationToken cancellationToken = default);
    Task<ServiceResult<List<BodyCodeDto>>> GetBodyCodesByModelAsync(int carModelId, CancellationToken cancellationToken = default);
    Task<ServiceResult<List<EngineCodeDto>>> GetEngineCodesByModelAsync(int carModelId, CancellationToken cancellationToken = default);

    Task<ServiceResult<List<PartCategoryDto>>> GetPartCategoriesAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<List<PartSubCategoryDto>>> GetSubCategoriesByCategoryAsync(int partCategoryId, CancellationToken cancellationToken = default);
}
