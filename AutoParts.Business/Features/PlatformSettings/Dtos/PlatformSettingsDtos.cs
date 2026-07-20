namespace AutoParts.Business.Features.PlatformSettings.Dtos;

public class AdminPlatformSettingsDto
{
    public List<AdminPlatformSettingGroupDto> Groups { get; set; } = new();
}

public class AdminPlatformSettingGroupDto
{
    public string Group { get; set; } = string.Empty;
    public List<AdminPlatformSettingItemDto> Settings { get; set; } = new();
}

public class AdminPlatformSettingItemDto
{
    public string Key { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string ValueType { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public string? Description { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class UpdatePlatformSettingsRequest
{
    public List<UpdatePlatformSettingItemRequest> Settings { get; set; } = new();
}

public class UpdatePlatformSettingItemRequest
{
    public string Key { get; set; } = string.Empty;
    public string? Value { get; set; }
}

public class PublicPlatformSettingsDto
{
    public PublicSiteSettingsDto Site { get; set; } = new();
    public PublicContactSettingsDto Contact { get; set; } = new();
    public PublicBannerSettingsDto Banner { get; set; } = new();
    public PublicPromotionSettingsDto Promotions { get; set; } = new();
}

public class PublicSiteSettingsDto { public string Name { get; set; } = "AutoParts"; public string Description { get; set; } = string.Empty; }
public class PublicContactSettingsDto { public string? SupportEmail { get; set; } public string? Phone { get; set; } public string? Whatsapp { get; set; } public string? Address { get; set; } public string? WorkingHours { get; set; } }
public class PublicBannerSettingsDto { public bool Enabled { get; set; } public string? Title { get; set; } public string? Message { get; set; } public string Severity { get; set; } = "info"; public string? LinkLabel { get; set; } public string? LinkUrl { get; set; } }
public class PublicPromotionSettingsDto { public bool HomepagePromotedFeedEnabled { get; set; } = true; public int MaxHomepagePromotedCards { get; set; } = 4; }
