using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Admin;

public class BlockedKeyword : SoftDeleteEntity
{
    public string Keyword { get; set; } = null!;
    public string NormalizedKeyword { get; set; } = null!;

    // Example: listing, message, profile, all.
    public string ScopeCode { get; set; } = "all";

    public string? Reason { get; set; }

    public bool IsActive { get; set; } = true;
}
