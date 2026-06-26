using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Identity;

public class UserActivityLog : BaseEntity
{
    public int? AppUserId { get; set; }
    public AppUser? AppUser { get; set; }

    // Example: login_success, login_failed, logout, password_changed, phone_verified.
    public string ActionCode { get; set; } = null!;

    public string? Description { get; set; }

    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
