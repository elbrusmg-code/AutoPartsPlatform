namespace AutoParts.Business.Features.Catalog.Admin.Dtos;

public class AdminPartCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public int SubCategoryCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}

public class AdminPartSubCategoryDto
{
    public int Id { get; set; }
    public int PartCategoryId { get; set; }
    public string? PartCategoryName { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}

public class AdminBrandDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? LogoUrl { get; set; }
    public string? CountryName { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public int ModelCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}

public class AdminCityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}

public class SaveCatalogItemRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public string? LogoUrl { get; set; }
    public string? CountryName { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public int? PartCategoryId { get; set; }
    public Dictionary<string, string>? NameTranslations { get; set; }

    // Vehicle catalog additions
    public int? BrandId { get; set; }
    public int? CarModelId { get; set; }
    public int? CarGenerationId { get; set; }
    public string? Code { get; set; }
    public string? MainCode { get; set; }
    public string? DisplayName { get; set; }
    public string? BodyTypeName { get; set; }
    public string? FuelTypeName { get; set; }
    public decimal? Displacement { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
}

public class AdminCarModelDto
{
    public int Id { get; set; }
    public int BrandId { get; set; }
    public string? BrandName { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? DisplayName { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public int GenerationCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}

public class AdminCarGenerationDto
{
    public int Id { get; set; }
    public int CarModelId { get; set; }
    public string? CarModelName { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? MainCode { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}

public class AdminEngineCodeDto
{
    public int Id { get; set; }
    public int CarModelId { get; set; }
    public string? CarModelName { get; set; }
    public int? CarGenerationId { get; set; }
    public string? CarGenerationName { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? FuelTypeName { get; set; }
    public decimal? Displacement { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}

public class AdminBodyCodeDto
{
    public int Id { get; set; }
    public int CarModelId { get; set; }
    public string? CarModelName { get; set; }
    public int? CarGenerationId { get; set; }
    public string? CarGenerationName { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? BodyTypeName { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}

public class UpdateCatalogItemStatusRequest
{
    public bool IsActive { get; set; }
}
