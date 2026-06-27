using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Identity.Dtos;

namespace AutoParts.Business.Features.Identity.Interfaces;

public interface IAuthService
{
    Task<ServiceResult<AuthResponseDto>> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AuthResponseDto>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AuthResponseDto>> RefreshTokenAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> LogoutAsync(
        LogoutRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<UserProfileDto>> GetProfileAsync(
        int userId,
        CancellationToken cancellationToken = default);
}
