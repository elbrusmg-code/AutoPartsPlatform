using AutoParts.Core.Entities.Identity;

namespace AutoParts.Data.Repositories.Interfaces;

public interface IIdentityRepository
{
    Task<AppUser?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<AppUser?> GetUserByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);

    Task<AppUser?> GetUserByPhoneAsync(string normalizedPhoneNumber, CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken = default);

    Task<bool> PhoneExistsAsync(string normalizedPhoneNumber, CancellationToken cancellationToken = default);

    Task<List<RefreshToken>> GetActiveRefreshTokensAsync(int appUserId, CancellationToken cancellationToken = default);

    Task<UserOtpCode?> GetLatestActiveOtpAsync(string? phoneNumber, string? email, CancellationToken cancellationToken = default);
}
