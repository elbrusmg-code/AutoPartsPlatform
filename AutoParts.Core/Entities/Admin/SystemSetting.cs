using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Admin;

public class SystemSetting : SoftDeleteEntity
{
    // Example: site_name, default_language, listing_auto_expire_days, max_listing_images.
    public string Key { get; set; } = null!;

    public string? Value { get; set; }

    // Example: string, number, boolean, json.
    // Keep as string for flexibility, not enum.
    public string ValueType { get; set; } = "string";

    public string? GroupName { get; set; }
    public string? Description { get; set; }

    public bool IsPublic { get; set; }
    public bool IsEditable { get; set; } = true;

}
