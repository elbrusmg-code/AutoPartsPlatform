using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Parts;

public class PartAlias : SoftDeleteEntity
{
    public int? PartCategoryId { get; set; }
    public PartCategory? PartCategory { get; set; }

    public int? PartSubCategoryId { get; set; }
    public PartSubCategory? PartSubCategory { get; set; }

    // Example: fara, far, headlight
    public string Keyword { get; set; } = null!;

    // Lowercase/normalized version for search.
    public string NormalizedKeyword { get; set; } = null!;

    // Example: az, ru, en. Keep as string for now.
    public string? LanguageCode { get; set; }

    public bool IsActive { get; set; } = true;
}
