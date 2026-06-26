using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Common;

public class Language : SoftDeleteEntity
{
    public string Code { get; set; } = null!; // az, ru, en
    public string Name { get; set; } = null!;

    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
}
