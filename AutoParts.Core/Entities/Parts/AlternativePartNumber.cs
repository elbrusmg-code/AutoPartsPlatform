using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Parts;

public class AlternativePartNumber : SoftDeleteEntity
{
    public int? OemNumberId { get; set; }
    public OemNumber? OemNumber { get; set; }

    public string Number { get; set; } = null!;

    // Example: Bosch, Valeo, Febi, aftermarket, supplier code
    public string? SourceName { get; set; }

    public bool IsActive { get; set; } = true;
}
