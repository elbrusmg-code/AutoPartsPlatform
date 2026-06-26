using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Parts;

public class PartCategory : SoftDeleteEntity
{
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;

    public string? Description { get; set; }
    public string? IconUrl { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<PartSubCategory> SubCategories { get; set; } = new List<PartSubCategory>();
    public ICollection<PartAlias> Aliases { get; set; } = new List<PartAlias>();
}
