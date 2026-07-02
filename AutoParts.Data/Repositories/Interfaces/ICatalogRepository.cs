using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Localization;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Entities.Vehicle;

namespace AutoParts.Data.Repositories.Interfaces;

public interface ICatalogRepository
{
    Task<List<City>> GetActiveCitiesAsync(CancellationToken cancellationToken = default);
    Task<List<SellerProfileType>> GetActiveSellerProfileTypesAsync(CancellationToken cancellationToken = default);
    Task<List<Currency>> GetActiveCurrenciesAsync(CancellationToken cancellationToken = default);
    Task<List<Language>> GetActiveLanguagesAsync(CancellationToken cancellationToken = default);

    Task<List<Brand>> GetActiveBrandsAsync(CancellationToken cancellationToken = default);
    Task<List<CarModel>> GetModelsByBrandAsync(int brandId, CancellationToken cancellationToken = default);
    Task<List<CarGeneration>> GetGenerationsByModelAsync(int carModelId, CancellationToken cancellationToken = default);
    Task<List<BodyCode>> GetBodyCodesByModelAsync(int carModelId, CancellationToken cancellationToken = default);
    Task<List<EngineCode>> GetEngineCodesByModelAsync(int carModelId, CancellationToken cancellationToken = default);

    Task<List<PartCategory>> GetActivePartCategoriesAsync(CancellationToken cancellationToken = default);
    Task<List<PartSubCategory>> GetSubCategoriesByCategoryAsync(int partCategoryId, CancellationToken cancellationToken = default);
    Task<List<EntityTranslation>> GetEntityTranslationsAsync(
        string entityName,
        string fieldName,
        IReadOnlyCollection<int> entityIds,
        CancellationToken cancellationToken = default);

    Task<List<PartAlias>> SearchPartAliasesAsync(string normalizedKeyword, CancellationToken cancellationToken = default);
    Task<List<OemNumber>> SearchOemNumbersAsync(string number, CancellationToken cancellationToken = default);
    Task<List<AlternativePartNumber>> SearchAlternativePartNumbersAsync(string number, CancellationToken cancellationToken = default);
}
