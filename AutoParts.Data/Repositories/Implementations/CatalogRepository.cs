using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Localization;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Entities.Vehicle;
using AutoParts.Data.Context;
using AutoParts.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Repositories.Implementations;

public class CatalogRepository : ICatalogRepository
{
    private readonly AutoPartsDbContext _context;

    public CatalogRepository(AutoPartsDbContext context)
    {
        _context = context;
    }

    public async Task<List<City>> GetActiveCitiesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Cities
            .AsNoTracking()
            .Where(city => city.IsActive)
            .OrderBy(city => city.DisplayOrder)
            .ThenBy(city => city.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<SellerProfileType>> GetActiveSellerProfileTypesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SellerProfileTypes
            .AsNoTracking()
            .Where(type => type.IsActive)
            .OrderBy(type => type.DisplayOrder)
            .ThenBy(type => type.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Currency>> GetActiveCurrenciesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Currencies
            .AsNoTracking()
            .Where(currency => currency.IsActive)
            .OrderByDescending(currency => currency.IsDefault)
            .ThenBy(currency => currency.Code)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Language>> GetActiveLanguagesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Languages
            .AsNoTracking()
            .Where(language => language.IsActive)
            .OrderByDescending(language => language.IsDefault)
            .ThenBy(language => language.Code)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Brand>> GetActiveBrandsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Brands
            .AsNoTracking()
            .Where(brand => brand.IsActive)
            .OrderBy(brand => brand.DisplayOrder)
            .ThenBy(brand => brand.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<CarModel>> GetModelsByBrandAsync(int brandId, CancellationToken cancellationToken = default)
    {
        return await _context.CarModels
            .AsNoTracking()
            .Where(model => model.BrandId == brandId && model.IsActive)
            .OrderBy(model => model.DisplayOrder)
            .ThenBy(model => model.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<CarGeneration>> GetGenerationsByModelAsync(int carModelId, CancellationToken cancellationToken = default)
    {
        return await _context.CarGenerations
            .AsNoTracking()
            .Where(generation => generation.CarModelId == carModelId && generation.IsActive)
            .OrderBy(generation => generation.DisplayOrder)
            .ThenBy(generation => generation.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<BodyCode>> GetBodyCodesByModelAsync(int carModelId, CancellationToken cancellationToken = default)
    {
        return await _context.BodyCodes
            .AsNoTracking()
            .Where(bodyCode => bodyCode.CarModelId == carModelId && bodyCode.IsActive)
            .OrderBy(bodyCode => bodyCode.DisplayOrder)
            .ThenBy(bodyCode => bodyCode.Code)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<EngineCode>> GetEngineCodesByModelAsync(int carModelId, CancellationToken cancellationToken = default)
    {
        return await _context.EngineCodes
            .AsNoTracking()
            .Where(engineCode => engineCode.CarModelId == carModelId && engineCode.IsActive)
            .OrderBy(engineCode => engineCode.Code)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<PartCategory>> GetActivePartCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.PartCategories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<PartSubCategory>> GetSubCategoriesByCategoryAsync(int partCategoryId, CancellationToken cancellationToken = default)
    {
        return await _context.PartSubCategories
            .AsNoTracking()
            .Where(subCategory => subCategory.PartCategoryId == partCategoryId && subCategory.IsActive)
            .OrderBy(subCategory => subCategory.DisplayOrder)
            .ThenBy(subCategory => subCategory.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<EntityTranslation>> GetEntityTranslationsAsync(
        string entityName,
        string fieldName,
        IReadOnlyCollection<int> entityIds,
        CancellationToken cancellationToken = default)
    {
        if (entityIds.Count == 0)
            return new List<EntityTranslation>();

        return await _context.EntityTranslations
            .AsNoTracking()
            .Include(translation => translation.Language)
            .Where(translation => translation.IsActive &&
                translation.EntityName == entityName &&
                translation.FieldName == fieldName &&
                entityIds.Contains(translation.EntityId))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<PartAlias>> SearchPartAliasesAsync(string normalizedKeyword, CancellationToken cancellationToken = default)
    {
        normalizedKeyword = normalizedKeyword.Trim().ToLowerInvariant();

        return await _context.PartAliases
            .AsNoTracking()
            .Include(alias => alias.PartCategory)
            .Include(alias => alias.PartSubCategory)
            .Where(alias => alias.IsActive && alias.NormalizedKeyword.Contains(normalizedKeyword))
            .OrderBy(alias => alias.Keyword)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<OemNumber>> SearchOemNumbersAsync(string number, CancellationToken cancellationToken = default)
    {
        return await _context.OemNumbers
            .AsNoTracking()
            .Include(oemNumber => oemNumber.AlternativeNumbers)
            .AsSplitQuery()
            .Where(oemNumber => oemNumber.IsActive && oemNumber.Number.Contains(number))
            .OrderBy(oemNumber => oemNumber.Number)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AlternativePartNumber>> SearchAlternativePartNumbersAsync(string number, CancellationToken cancellationToken = default)
    {
        return await _context.AlternativePartNumbers
            .AsNoTracking()
            .Include(alternativeNumber => alternativeNumber.OemNumber)
            .Where(alternativeNumber => alternativeNumber.IsActive && alternativeNumber.Number.Contains(number))
            .OrderBy(alternativeNumber => alternativeNumber.Number)
            .ToListAsync(cancellationToken);
    }
}
