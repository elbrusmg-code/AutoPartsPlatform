using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Common;

public class Currency : SoftDeleteEntity
{
    public string Code { get; set; } = null!; // AZN, USD, EUR
    public string Name { get; set; } = null!;
    public string? Symbol { get; set; }

    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
}
