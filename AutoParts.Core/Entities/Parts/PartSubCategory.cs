using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Parts;

public class PartSubCategory : SoftDeleteEntity
{
    public int PartCategoryId { get; set; }
    public PartCategory PartCategory { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;

    public string? Description { get; set; }
    public string? IconUrl { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<PartAlias> Aliases { get; set; } = new List<PartAlias>();
}
