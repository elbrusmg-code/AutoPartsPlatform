using AutoParts.Core.Common;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Identity;

public class UserOtpCode : BaseEntity
{
    public int? AppUserId { get; set; }
    public AppUser? AppUser { get; set; }

    // For guest/pre-registration OTP flows.
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }

    // Example: PhoneOtp, EmailPassword. Use existing enum for provider context.
    public AuthProviderType ProviderType { get; set; } = AuthProviderType.PhoneOtp;

    // Store hash, not raw OTP code.
    public string CodeHash { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UsedAt { get; set; }

    public int AttemptCount { get; set; }

    public string? IpAddress { get; set; }

    public bool IsUsed => UsedAt.HasValue;
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsActive => !IsUsed && !IsExpired;
}
