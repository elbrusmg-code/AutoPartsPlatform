using AutoParts.Core.Common;
using AutoParts.Core.Entities.Common;

namespace AutoParts.Core.Entities.Localization;

public class EntityTranslation : SoftDeleteEntity
{
    public int LanguageId { get; set; }
    public Language Language { get; set; } = null!;

    // Example: PartCategory, PartSubCategory, SellerProfileType, PromotionPackage, ReportReasonType.
    public string EntityName { get; set; } = null!;

    public int EntityId { get; set; }

    // Example: Name, Description, Slug, SeoTitle, SeoDescription.
    public string FieldName { get; set; } = null!;

    public string Value { get; set; } = null!;

    public bool IsActive { get; set; } = true;
}
