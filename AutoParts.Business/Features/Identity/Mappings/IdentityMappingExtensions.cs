using AutoParts.Business.Features.Identity.Dtos;
using AutoParts.Core.Entities.Identity;

namespace AutoParts.Business.Features.Identity.Mappings;

public static class IdentityMappingExtensions
{
    public static UserProfileDto ToProfileDto(this AppUser user)
    {
        return new UserProfileDto
        {
            Id = user.Id,
            FullName = user.FullName ?? string.Empty,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role.ToString(),
            IsActive = user.IsActive && !user.IsBanned,
            CreatedAt = user.CreatedAt
        };
    }
}
