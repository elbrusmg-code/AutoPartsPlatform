using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Catalog.Dtos;
using AutoParts.Business.Features.Catalog.Interfaces;
using AutoParts.Business.Features.Catalog.Mappings;
using AutoParts.Core.Entities.Parts;
using AutoParts.Data.Repositories.Interfaces;

namespace AutoParts.Business.Features.Catalog.Services;

public class CatalogService : ICatalogService
{
    private readonly ICatalogRepository _catalogRepository;
    private readonly IBusinessLocalizer _localizer;

    public CatalogService(
        ICatalogRepository catalogRepository,
        IBusinessLocalizer localizer)
    {
        _catalogRepository = catalogRepository;
        _localizer = localizer;
    }

    public async Task<ServiceResult<List<CityDto>>> GetCitiesAsync(CancellationToken cancellationToken = default)
    {
        var cities = await _catalogRepository.GetActiveCitiesAsync(cancellationToken);

        return ServiceResult<List<CityDto>>.Success(
            cities.ToDtoList(),
            _localizer["Catalog.CitiesLoaded"]);
    }

    public async Task<ServiceResult<List<SellerProfileTypeDto>>> GetSellerProfileTypesAsync(CancellationToken cancellationToken = default)
    {
        var sellerProfileTypes = await _catalogRepository.GetActiveSellerProfileTypesAsync(cancellationToken);

        return ServiceResult<List<SellerProfileTypeDto>>.Success(
            sellerProfileTypes.ToDtoList(),
            _localizer["Catalog.SellerProfileTypesLoaded"]);
    }

    public async Task<ServiceResult<List<CurrencyDto>>> GetCurrenciesAsync(CancellationToken cancellationToken = default)
    {
        var currencies = await _catalogRepository.GetActiveCurrenciesAsync(cancellationToken);

        return ServiceResult<List<CurrencyDto>>.Success(
            currencies.ToDtoList(),
            _localizer["Catalog.CurrenciesLoaded"]);
    }

    public async Task<ServiceResult<List<LanguageDto>>> GetLanguagesAsync(CancellationToken cancellationToken = default)
    {
        var languages = await _catalogRepository.GetActiveLanguagesAsync(cancellationToken);

        return ServiceResult<List<LanguageDto>>.Success(
            languages.ToDtoList(),
            _localizer["Catalog.LanguagesLoaded"]);
    }

    public async Task<ServiceResult<List<BrandDto>>> GetBrandsAsync(CancellationToken cancellationToken = default)
    {
        var brands = await _catalogRepository.GetActiveBrandsAsync(cancellationToken);

        return ServiceResult<List<BrandDto>>.Success(
            brands.ToDtoList(),
            _localizer["Catalog.BrandsLoaded"]);
    }

    public async Task<ServiceResult<BrandDto>> GetBrandDetailAsync(int brandId, CancellationToken cancellationToken = default)
    {
        var brands = await _catalogRepository.GetActiveBrandsAsync(cancellationToken);
        var brand = brands.FirstOrDefault(entity => entity.Id == brandId);

        if (brand is null)
            return ServiceResult<BrandDto>.Failure(_localizer["Catalog.BrandNotFound"]);

        return ServiceResult<BrandDto>.Success(
            brand.ToDto(),
            _localizer["Catalog.BrandsLoaded"]);
    }

    public async Task<ServiceResult<List<CarModelDto>>> GetModelsByBrandAsync(int brandId, CancellationToken cancellationToken = default)
    {
        var models = await _catalogRepository.GetModelsByBrandAsync(brandId, cancellationToken);

        return ServiceResult<List<CarModelDto>>.Success(
            models.ToDtoList(),
            _localizer["Catalog.ModelsLoaded"]);
    }

    public async Task<ServiceResult<List<CarGenerationDto>>> GetGenerationsByModelAsync(int carModelId, CancellationToken cancellationToken = default)
    {
        var generations = await _catalogRepository.GetGenerationsByModelAsync(carModelId, cancellationToken);

        return ServiceResult<List<CarGenerationDto>>.Success(
            generations.ToDtoList(),
            _localizer["Catalog.GenerationsLoaded"]);
    }

    public async Task<ServiceResult<List<BodyCodeDto>>> GetBodyCodesByModelAsync(int carModelId, CancellationToken cancellationToken = default)
    {
        var bodyCodes = await _catalogRepository.GetBodyCodesByModelAsync(carModelId, cancellationToken);

        return ServiceResult<List<BodyCodeDto>>.Success(
            bodyCodes.ToDtoList(),
            _localizer["Catalog.BodyCodesLoaded"]);
    }

    public async Task<ServiceResult<List<EngineCodeDto>>> GetEngineCodesByModelAsync(int carModelId, CancellationToken cancellationToken = default)
    {
        var engineCodes = await _catalogRepository.GetEngineCodesByModelAsync(carModelId, cancellationToken);

        return ServiceResult<List<EngineCodeDto>>.Success(
            engineCodes.ToDtoList(),
            _localizer["Catalog.EngineCodesLoaded"]);
    }

    public async Task<ServiceResult<List<PartCategoryDto>>> GetPartCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _catalogRepository.GetActivePartCategoriesAsync(cancellationToken);
        var translations = await GetNameTranslationsAsync(
            nameof(PartCategory),
            categories.Select(category => category.Id).ToList(),
            cancellationToken);
        var items = categories.ToDtoList();
        ApplyNameTranslations(items, translations);

        return ServiceResult<List<PartCategoryDto>>.Success(
            items,
            _localizer["Catalog.PartCategoriesLoaded"]);
    }

    public async Task<ServiceResult<List<PartSubCategoryDto>>> GetSubCategoriesByCategoryAsync(int partCategoryId, CancellationToken cancellationToken = default)
    {
        var subCategories = await _catalogRepository.GetSubCategoriesByCategoryAsync(partCategoryId, cancellationToken);
        var translations = await GetNameTranslationsAsync(
            nameof(PartSubCategory),
            subCategories.Select(subCategory => subCategory.Id).ToList(),
            cancellationToken);
        var items = subCategories.ToDtoList();
        ApplyNameTranslations(items, translations);

        return ServiceResult<List<PartSubCategoryDto>>.Success(
            items,
            _localizer["Catalog.SubCategoriesLoaded"]);
    }

    private async Task<Dictionary<int, Dictionary<string, string>>> GetNameTranslationsAsync(
        string entityName,
        IReadOnlyCollection<int> entityIds,
        CancellationToken cancellationToken)
    {
        var translations = await _catalogRepository.GetEntityTranslationsAsync(
            entityName,
            "Name",
            entityIds,
            cancellationToken);

        return translations
            .Where(translation => !string.IsNullOrWhiteSpace(translation.Language?.Code))
            .GroupBy(translation => translation.EntityId)
            .ToDictionary(
                group => group.Key,
                group => group
                    .GroupBy(translation => translation.Language.Code)
                    .ToDictionary(
                        languageGroup => languageGroup.Key,
                        languageGroup => languageGroup.First().Value));
    }

    private static void ApplyNameTranslations(
        IEnumerable<PartCategoryDto> items,
        IReadOnlyDictionary<int, Dictionary<string, string>> translations)
    {
        foreach (var item in items)
        {
            if (translations.TryGetValue(item.Id, out var names))
                item.NameTranslations = names;
        }
    }

    private static void ApplyNameTranslations(
        IEnumerable<PartSubCategoryDto> items,
        IReadOnlyDictionary<int, Dictionary<string, string>> translations)
    {
        foreach (var item in items)
        {
            if (translations.TryGetValue(item.Id, out var names))
                item.NameTranslations = names;
        }
    }
}
