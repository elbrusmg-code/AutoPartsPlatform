using AutoParts.Core.Enums;

namespace AutoParts.Business.Common.Interfaces;

public interface ICurrentUserService
{
    int? UserId { get; }
    string? Email { get; }
    string? PhoneNumber { get; }
    UserRoleType? Role { get; }

    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
    bool IsSuperAdmin { get; }
}
