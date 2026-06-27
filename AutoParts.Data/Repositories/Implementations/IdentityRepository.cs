using AutoParts.Core.Entities.Identity;
using AutoParts.Data.Context;
using AutoParts.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Repositories.Implementations;

public class IdentityRepository : IIdentityRepository
{
    private readonly AutoPartsDbContext _context;

    public IdentityRepository(AutoPartsDbContext context)
    {
        _context = context;
    }

    public async Task<AppUser?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.AppUsers
            .AsNoTracking()
            .Include(user => user.RefreshTokens)
            .Include(user => user.LoginProviders)
            .Include(user => user.OtpCodes)
            .AsSplitQuery()
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
    }

    public async Task<AppUser?> GetUserByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return await _context.AppUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);
    }

    public async Task<AppUser?> GetUserByPhoneAsync(string normalizedPhoneNumber, CancellationToken cancellationToken = default)
    {
        return await _context.AppUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.NormalizedPhoneNumber == normalizedPhoneNumber, cancellationToken);
    }

    public async Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return await _context.AppUsers
            .AsNoTracking()
            .AnyAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);
    }

    public async Task<bool> PhoneExistsAsync(string normalizedPhoneNumber, CancellationToken cancellationToken = default)
    {
        return await _context.AppUsers
            .AsNoTracking()
            .AnyAsync(user => user.NormalizedPhoneNumber == normalizedPhoneNumber, cancellationToken);
    }

    public async Task<List<RefreshToken>> GetActiveRefreshTokensAsync(int appUserId, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        return await _context.RefreshTokens
            .AsNoTracking()
            .Where(token => token.AppUserId == appUserId &&
                token.RevokedAt == null &&
                token.ExpiresAt > utcNow)
            .OrderByDescending(token => token.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserOtpCode?> GetLatestActiveOtpAsync(string? phoneNumber, string? email, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        return await _context.UserOtpCodes
            .AsNoTracking()
            .Where(otp => otp.UsedAt == null &&
                otp.ExpiresAt > utcNow &&
                ((phoneNumber != null && otp.PhoneNumber == phoneNumber) ||
                    (email != null && otp.Email == email)))
            .OrderByDescending(otp => otp.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
