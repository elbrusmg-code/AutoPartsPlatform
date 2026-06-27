namespace AutoParts.Business.Features.Localization.Dtos;

public class SeoMetadataDto
{
    public int Id { get; set; }
    public string PageCode { get; set; } = string.Empty;
    public int? LanguageId { get; set; }
    public string? LanguageCode { get; set; }

    public string? EntityName { get; set; }
    public int? EntityId { get; set; }

    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }

    public string? OgTitle { get; set; }
    public string? OgDescription { get; set; }
    public string? OgImageUrl { get; set; }

    public string? CanonicalUrl { get; set; }
}
