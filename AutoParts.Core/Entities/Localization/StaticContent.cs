using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Localization;

public class StaticContent : SoftDeleteEntity
{
    // Example: about, terms, privacy, how_it_works, contact_info.
    public string Code { get; set; } = null!;

    // Default title. Translations will be stored in StaticContentTranslation.
    public string Title { get; set; } = null!;

    public string? Slug { get; set; }

    public string? Body { get; set; }

    public bool IsPublished { get; set; }
    public bool IsSystem { get; set; }

    public int DisplayOrder { get; set; }

    public ICollection<StaticContentTranslation> Translations { get; set; } = new List<StaticContentTranslation>();
}
