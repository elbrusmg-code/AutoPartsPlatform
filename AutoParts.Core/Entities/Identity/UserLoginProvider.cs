using AutoParts.Core.Common;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Identity;

public class UserLoginProvider : SoftDeleteEntity
{
    public int AppUserId { get; set; }
    public AppUser AppUser { get; set; } = null!;

    public AuthProviderType ProviderType { get; set; }

    // Example: Google subject id, phone number, email provider id.
    public string ProviderUserId { get; set; } = null!;

    public string? ProviderName { get; set; }

    public bool IsActive { get; set; } = true;
}
