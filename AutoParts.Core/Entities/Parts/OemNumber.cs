using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Parts;

public class OemNumber : SoftDeleteEntity
{
    // Example: 63117314531
    public string Number { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<AlternativePartNumber> AlternativeNumbers { get; set; } = new List<AlternativePartNumber>();
}
