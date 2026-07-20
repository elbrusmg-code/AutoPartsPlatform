using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.PlatformSettings.Dtos;

namespace AutoParts.Business.Features.PlatformSettings.Interfaces;

public interface IPlatformSettingsService
{
    Task EnsureDefaultsAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminPlatformSettingsDto>> GetAdminAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<AdminPlatformSettingsDto>> UpdateAsync(UpdatePlatformSettingsRequest request, int adminUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<PublicPlatformSettingsDto>> GetPublicAsync(CancellationToken cancellationToken = default);
}
