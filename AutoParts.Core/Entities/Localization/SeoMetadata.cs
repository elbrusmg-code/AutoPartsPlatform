using AutoParts.Core.Common;
using AutoParts.Core.Entities.Common;

namespace AutoParts.Core.Entities.Localization;

public class SeoMetadata : SoftDeleteEntity
{
    public int? LanguageId { get; set; }
    public Language? Language { get; set; }

    // Example: home, listings, category, brand, listing_detail, store_detail.
    public string PageCode { get; set; } = null!;

    // Optional entity binding for pages like category detail, brand detail, listing detail.
    public string? EntityName { get; set; }
    public int? EntityId { get; set; }

    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Keywords { get; set; }

    public string? OgTitle { get; set; }
    public string? OgDescription { get; set; }
    public string? OgImageUrl { get; set; }

    public bool IsActive { get; set; } = true;
}
