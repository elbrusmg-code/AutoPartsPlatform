using AutoParts.Core.Common;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Identity;

public class AppUser : SoftDeleteEntity
{
    public string? FullName { get; set; }

    public string? Email { get; set; }
    public string? NormalizedEmail { get; set; }
    public bool IsEmailVerified { get; set; }

    public string? PhoneNumber { get; set; }
    public string? NormalizedPhoneNumber { get; set; }
    public bool IsPhoneVerified { get; set; }

    public string? PasswordHash { get; set; }
    public string? PasswordSalt { get; set; }

    public UserRoleType Role { get; set; } = UserRoleType.User;
    public AuthProviderType AuthProviderType { get; set; } = AuthProviderType.EmailPassword;

    public string? AvatarUrl { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsBanned { get; set; }
    public string? BanReason { get; set; }
    public DateTime? BannedAt { get; set; }
    public int? BannedByUserId { get; set; }

    public DateTime? LastLoginAt { get; set; }
    public string? LastLoginIpAddress { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<UserLoginProvider> LoginProviders { get; set; } = new List<UserLoginProvider>();
    public ICollection<UserOtpCode> OtpCodes { get; set; } = new List<UserOtpCode>();
}
