using AutoParts.Core.Common;
using AutoParts.Core.Entities.Common;

namespace AutoParts.Core.Entities.Localization;

public class StaticContentTranslation : SoftDeleteEntity
{
    public int StaticContentId { get; set; }
    public StaticContent StaticContent { get; set; } = null!;

    public int LanguageId { get; set; }
    public Language Language { get; set; } = null!;

    public string Title { get; set; } = null!;
    public string? Slug { get; set; }
    public string? Body { get; set; }

    public string? SeoTitle { get; set; }
    public string? SeoDescription { get; set; }

    public bool IsPublished { get; set; }
}
