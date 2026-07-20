using AutoParts.Core.Enums;

namespace AutoParts.Business.Features.PartCodes;

public static class PartCodeNormalizer
{
    public static string Normalize(string? value) => string.Concat((value ?? string.Empty)
        .Trim().ToUpperInvariant().Where(char.IsLetterOrDigit));
}

public class PartCodeLookupDto
{
    public string InputCode { get; set; } = string.Empty;
    public string NormalizedCode { get; set; } = string.Empty;
    public string Disclaimer { get; set; } = "Bu nəticələr daxili katalog və saytdakı elan məlumatlarına əsaslanır. Rəsmi OEM təsdiqi deyil.";
    public string Status { get; set; } = "NotFound";
    public List<PartCodeItemDto> CatalogMatches { get; set; } = new();
    public List<PartCodeMarketplaceMatchDto> MarketplaceMatches { get; set; } = new();
    public List<PartCodeFitmentDto> CompatibleVehicles { get; set; } = new();
    public List<string> AlternativeCodes { get; set; } = new();
}
public class PartCodeItemDto
{
    public int Id { get; set; } public string PrimaryCode { get; set; } = string.Empty; public string PartName { get; set; } = string.Empty;
    public string? BrandName { get; set; } public int? CategoryId { get; set; } public int? SubCategoryId { get; set; }
    public string SourceType { get; set; } = string.Empty; public string VerificationStatus { get; set; } = string.Empty;
    public decimal? ConfidenceScore { get; set; } public string? Notes { get; set; } public bool IsActive { get; set; }
    public List<PartCodeAliasDto> Aliases { get; set; } = new(); public List<PartCodeFitmentDto> Fitments { get; set; } = new();
}
public class PartCodeAliasDto { public int Id { get; set; } public string Code { get; set; } = string.Empty; public string AliasType { get; set; } = string.Empty; public bool IsActive { get; set; } }
public class PartCodeFitmentDto
{
    public int Id { get; set; } public int? BrandId { get; set; } public string? BrandName { get; set; }
    public int? CarModelId { get; set; } public string? CarModelName { get; set; } public int? CarGenerationId { get; set; } public string? CarGenerationName { get; set; }
    public int? BodyCodeId { get; set; } public string? BodyCode { get; set; } public int? EngineCodeId { get; set; } public string? EngineCode { get; set; }
    public int? YearFrom { get; set; } public int? YearTo { get; set; } public string? Notes { get; set; } public bool IsActive { get; set; }
}
public class PartCodeMarketplaceMatchDto
{
    public int Id { get; set; } public string Title { get; set; } = string.Empty; public string Slug { get; set; } = string.Empty;
    public decimal Price { get; set; } public string? CurrencyCode { get; set; } public string? MainImageUrl { get; set; }
    public string MatchType { get; set; } = string.Empty; public string? OemCode { get; set; } public string? AlternativeCode { get; set; }
    public List<PartCodeFitmentDto> Fitments { get; set; } = new();
}
public class UpsertPartCodeItemRequest
{
    public string PrimaryCode { get; set; } = string.Empty; public string PartName { get; set; } = string.Empty; public string? BrandName { get; set; }
    public int? CategoryId { get; set; } public int? SubCategoryId { get; set; } public PartCodeSourceType SourceType { get; set; } = PartCodeSourceType.Admin;
    public PartCodeVerificationStatus VerificationStatus { get; set; } = PartCodeVerificationStatus.Unverified; public decimal? ConfidenceScore { get; set; }
    public string? Notes { get; set; } public bool IsActive { get; set; } = true;
}
public class ChangePartCodeStatusRequest { public PartCodeVerificationStatus VerificationStatus { get; set; } public bool IsActive { get; set; } = true; }
public class AddPartCodeAliasRequest { public string Code { get; set; } = string.Empty; public PartCodeAliasType AliasType { get; set; } }
public class AddPartCodeFitmentRequest
{
    public int? BrandId { get; set; } public int? CarModelId { get; set; } public int? CarGenerationId { get; set; }
    public int? BodyCodeId { get; set; } public int? EngineCodeId { get; set; } public int? YearFrom { get; set; } public int? YearTo { get; set; }
    public string? Notes { get; set; }
}
