using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AutoParts.Business.Common.Interfaces;
using AutoParts.Core.Enums;

namespace AutoParts.Api.Common.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? UserId => TryGetUserId();

    public string? Email => User?.FindFirstValue(ClaimTypes.Email);

    public string? PhoneNumber => User?.FindFirstValue(ClaimTypes.MobilePhone);

    public UserRoleType? Role => TryGetRole();

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public bool IsAdmin => Role is UserRoleType.Admin or UserRoleType.SuperAdmin;

    public bool IsSuperAdmin => Role is UserRoleType.SuperAdmin;

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    private int? TryGetUserId()
    {
        var value = User?.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User?.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
            User?.FindFirstValue("sub");

        return int.TryParse(value, out var userId) ? userId : null;
    }

    private UserRoleType? TryGetRole()
    {
        var value = User?.FindFirstValue(ClaimTypes.Role);
        return Enum.TryParse<UserRoleType>(value, ignoreCase: true, out var role)
            ? role
            : null;
    }
}
