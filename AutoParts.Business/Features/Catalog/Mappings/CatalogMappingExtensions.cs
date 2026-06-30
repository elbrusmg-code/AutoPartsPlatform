using System.Globalization;
using AutoParts.Business.Features.Catalog.Dtos;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Entities.Vehicle;

namespace AutoParts.Business.Features.Catalog.Mappings;

public static class CatalogMappingExtensions
{
    public static CityDto ToDto(this City entity)
    {
        return new CityDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Slug = entity.Slug,
            DisplayOrder = entity.DisplayOrder
        };
    }

    public static CurrencyDto ToDto(this Currency entity)
    {
        return new CurrencyDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            Symbol = entity.Symbol,
            IsDefault = entity.IsDefault
        };
    }

    public static LanguageDto ToDto(this Language entity)
    {
        return new LanguageDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            IsDefault = entity.IsDefault
        };
    }

    public static BrandDto ToDto(this Brand entity)
    {
        return new BrandDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Slug = entity.Slug,
            LogoUrl = entity.LogoUrl,
            CountryName = entity.CountryName,
            DisplayOrder = entity.DisplayOrder
        };
    }

    public static CarModelDto ToDto(this CarModel entity)
    {
        return new CarModelDto
        {
            Id = entity.Id,
            BrandId = entity.BrandId,
            Name = entity.Name,
            Slug = entity.Slug,
            DisplayName = entity.DisplayName
        };
    }

    public static CarGenerationDto ToDto(this CarGeneration entity)
    {
        return new CarGenerationDto
        {
            Id = entity.Id,
            CarModelId = entity.CarModelId,
            Name = entity.Name,
            MainCode = entity.MainCode,
            YearFrom = entity.YearFrom,
            YearTo = entity.YearTo
        };
    }

    public static BodyCodeDto ToDto(this BodyCode entity)
    {
        return new BodyCodeDto
        {
            Id = entity.Id,
            CarModelId = entity.CarModelId,
            CarGenerationId = entity.CarGenerationId,
            Code = entity.Code,
            BodyTypeName = entity.BodyTypeName
        };
    }

    public static EngineCodeDto ToDto(this EngineCode entity)
    {
        return new EngineCodeDto
        {
            Id = entity.Id,
            CarModelId = entity.CarModelId,
            CarGenerationId = entity.CarGenerationId,
            Code = entity.Code,
            Name = entity.Name,
            FuelTypeName = entity.FuelTypeName,
            Displacement = ToNullableDecimal(entity.Displacement)
        };
    }

    public static PartCategoryDto ToDto(this PartCategory entity)
    {
        return new PartCategoryDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Slug = entity.Slug,
            Description = entity.Description,
            IconUrl = entity.IconUrl,
            DisplayOrder = entity.DisplayOrder
        };
    }

    public static PartSubCategoryDto ToDto(this PartSubCategory entity)
    {
        return new PartSubCategoryDto
        {
            Id = entity.Id,
            PartCategoryId = entity.PartCategoryId,
            Name = entity.Name,
            Slug = entity.Slug,
            Description = entity.Description,
            IconUrl = entity.IconUrl
        };
    }

    public static SellerProfileTypeDto ToDto(this SellerProfileType entity)
    {
        return new SellerProfileTypeDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            DisplayOrder = entity.DisplayOrder
        };
    }

    public static List<CityDto> ToDtoList(this IEnumerable<City> entities)
    {
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public static List<SellerProfileTypeDto> ToDtoList(this IEnumerable<SellerProfileType> entities)
    {
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public static List<CurrencyDto> ToDtoList(this IEnumerable<Currency> entities)
    {
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public static List<LanguageDto> ToDtoList(this IEnumerable<Language> entities)
    {
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public static List<BrandDto> ToDtoList(this IEnumerable<Brand> entities)
    {
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public static List<CarModelDto> ToDtoList(this IEnumerable<CarModel> entities)
    {
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public static List<CarGenerationDto> ToDtoList(this IEnumerable<CarGeneration> entities)
    {
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public static List<BodyCodeDto> ToDtoList(this IEnumerable<BodyCode> entities)
    {
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public static List<EngineCodeDto> ToDtoList(this IEnumerable<EngineCode> entities)
    {
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public static List<PartCategoryDto> ToDtoList(this IEnumerable<PartCategory> entities)
    {
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public static List<PartSubCategoryDto> ToDtoList(this IEnumerable<PartSubCategory> entities)
    {
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    private static decimal? ToNullableDecimal(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var invariantValue))
            return invariantValue;

        if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out var currentCultureValue))
            return currentCultureValue;

        return null;
    }
}
