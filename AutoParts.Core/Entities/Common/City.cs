using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Common;

public class City : SoftDeleteEntity
{
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
