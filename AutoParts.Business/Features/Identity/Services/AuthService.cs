using System.Security.Cryptography;
using System.Text;
using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Identity.Dtos;
using AutoParts.Business.Features.Identity.Interfaces;
using AutoParts.Business.Features.Identity.Mappings;
using AutoParts.Core.Entities.Identity;
using AutoParts.Core.Enums;
using AutoParts.Data.Repositories.Interfaces;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Identity.Services;

public class AuthService : IAuthService
{
    private readonly IIdentityRepository _identityRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IBusinessLocalizer _localizer;

    public AuthService(
        IIdentityRepository identityRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IBusinessLocalizer localizer)
    {
        _identityRepository = identityRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _localizer = localizer;
    }

    public async Task<ServiceResult<AuthResponseDto>> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateRegisterRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<AuthResponseDto>.Failure(validationErrors);

        var normalizedEmail = NormalizeEmail(request.Email);
        var normalizedPhone = NormalizePhone(request.PhoneNumber);

        if (normalizedEmail is not null &&
            await _identityRepository.EmailExistsAsync(normalizedEmail, cancellationToken))
        {
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Auth.EmailAlreadyExists"]);
        }

        if (normalizedPhone is not null &&
            await _identityRepository.PhoneExistsAsync(normalizedPhone, cancellationToken))
        {
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Auth.PhoneAlreadyExists"]);
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var user = new AppUser
            {
                FullName = request.FullName.Trim(),
                Email = request.Email?.Trim(),
                NormalizedEmail = normalizedEmail,
                PhoneNumber = request.PhoneNumber?.Trim(),
                NormalizedPhoneNumber = normalizedPhone,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Role = UserRoleType.User,
                AuthProviderType = AuthProviderType.EmailPassword,
                IsActive = true
            };

            await _unitOfWork.Repository<AppUser>().AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = await CreateAuthResponseAsync(user, cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult<AuthResponseDto>.Success(response, _localizer["Auth.Registered"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateLoginRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<AuthResponseDto>.Failure(validationErrors);

        var user = await FindUserByLoginAsync(request.Login, cancellationToken);

        if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash))
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Auth.InvalidCredentials"]);

        if (!user.IsActive || user.IsBanned)
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Auth.UserInactive"]);

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Auth.InvalidCredentials"]);

        try
        {
            var response = await CreateAuthResponseAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<AuthResponseDto>.Success(response, _localizer["Auth.LoggedIn"]);
        }
        catch
        {
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<AuthResponseDto>> RefreshTokenAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.RefreshToken))
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Auth.RefreshTokenInvalid"]);

        var tokenHash = HashToken(request.RefreshToken);
        var refreshToken = await _unitOfWork.Repository<RefreshToken>()
            .Query()
            .Include(token => token.AppUser)
            .FirstOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        if (refreshToken is null)
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Auth.RefreshTokenInvalid"]);

        if (refreshToken.RevokedAt.HasValue)
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Auth.RefreshTokenInvalid"]);

        if (refreshToken.ExpiresAt <= DateTime.UtcNow)
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Auth.RefreshTokenExpired"]);

        if (!refreshToken.AppUser.IsActive || refreshToken.AppUser.IsBanned)
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Auth.UserInactive"]);

        try
        {
            var tokens = CreateTokens(refreshToken.AppUser);
            var newTokenHash = HashToken(tokens.RefreshToken);

            refreshToken.RevokedAt = DateTime.UtcNow;
            refreshToken.ReplacedByTokenHash = newTokenHash;
            _unitOfWork.Repository<RefreshToken>().Update(refreshToken);

            await _unitOfWork.Repository<RefreshToken>().AddAsync(new RefreshToken
            {
                AppUserId = refreshToken.AppUserId,
                TokenHash = newTokenHash,
                ExpiresAt = tokens.RefreshTokenExpiresAt,
                CreatedAt = DateTime.UtcNow
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<AuthResponseDto>.Success(
                new AuthResponseDto
                {
                    User = refreshToken.AppUser.ToProfileDto(),
                    Tokens = tokens
                },
                _localizer["Auth.TokenRefreshed"]);
        }
        catch
        {
            return ServiceResult<AuthResponseDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<bool>> LogoutAsync(
        LogoutRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || request.UserId <= 0 || string.IsNullOrWhiteSpace(request.RefreshToken))
            return ServiceResult<bool>.Success(true, _localizer["Auth.LoggedOut"]);

        var tokenHash = HashToken(request.RefreshToken);
        var refreshToken = await _unitOfWork.Repository<RefreshToken>()
            .Query()
            .FirstOrDefaultAsync(
                token => token.AppUserId == request.UserId && token.TokenHash == tokenHash,
                cancellationToken);

        if (refreshToken is not null && !refreshToken.RevokedAt.HasValue)
        {
            refreshToken.RevokedAt = DateTime.UtcNow;
            _unitOfWork.Repository<RefreshToken>().Update(refreshToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return ServiceResult<bool>.Success(true, _localizer["Auth.LoggedOut"]);
    }

    public async Task<ServiceResult<UserProfileDto>> GetProfileAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            return ServiceResult<UserProfileDto>.Failure(_localizer["Auth.UserNotFound"]);

        var user = await _identityRepository.GetUserByIdAsync(userId, cancellationToken);

        if (user is null)
            return ServiceResult<UserProfileDto>.Failure(_localizer["Auth.UserNotFound"]);

        return ServiceResult<UserProfileDto>.Success(
            user.ToProfileDto(),
            _localizer["Auth.UserLoaded"]);
    }

    private async Task<AuthResponseDto> CreateAuthResponseAsync(
        AppUser user,
        CancellationToken cancellationToken)
    {
        var tokens = CreateTokens(user);

        await _unitOfWork.Repository<RefreshToken>().AddAsync(new RefreshToken
        {
            AppUserId = user.Id,
            TokenHash = HashToken(tokens.RefreshToken),
            ExpiresAt = tokens.RefreshTokenExpiresAt,
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);

        return new AuthResponseDto
        {
            User = user.ToProfileDto(),
            Tokens = tokens
        };
    }

    private AuthTokenDto CreateTokens(AppUser user)
    {
        return new AuthTokenDto
        {
            AccessToken = _tokenService.GenerateAccessToken(user),
            AccessTokenExpiresAt = _tokenService.GetAccessTokenExpirationUtc(),
            RefreshToken = _tokenService.GenerateRefreshToken(),
            RefreshTokenExpiresAt = _tokenService.GetRefreshTokenExpirationUtc()
        };
    }

    private async Task<AppUser?> FindUserByLoginAsync(
        string login,
        CancellationToken cancellationToken)
    {
        var normalizedLogin = login.Trim();

        return normalizedLogin.Contains('@')
            ? await _identityRepository.GetUserByEmailAsync(NormalizeEmail(normalizedLogin)!, cancellationToken)
            : await _identityRepository.GetUserByPhoneAsync(NormalizePhone(normalizedLogin)!, cancellationToken);
    }

    private List<string> ValidateRegisterRequest(RegisterRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.FullName))
            errors.Add(_localizer["Auth.FullNameRequired"]);

        if (string.IsNullOrWhiteSpace(request.Email) && string.IsNullOrWhiteSpace(request.PhoneNumber))
        {
            errors.Add(_localizer["Auth.EmailRequired"]);
            errors.Add(_localizer["Auth.PhoneRequired"]);
        }

        ValidatePassword(request.Password, errors);

        return errors;
    }

    private List<string> ValidateLoginRequest(LoginRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Login))
            errors.Add(_localizer["Auth.InvalidCredentials"]);

        ValidatePassword(request.Password, errors);

        return errors;
    }

    private void ValidatePassword(string? password, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            errors.Add(_localizer["Auth.PasswordRequired"]);
            return;
        }

        if (password.Length < 6)
            errors.Add(_localizer["Auth.PasswordTooShort"]);
    }

    private static string? NormalizeEmail(string? email)
    {
        return string.IsNullOrWhiteSpace(email)
            ? null
            : email.Trim().ToLowerInvariant();
    }

    private static string? NormalizePhone(string? phoneNumber)
    {
        return string.IsNullOrWhiteSpace(phoneNumber)
            ? null
            : phoneNumber.Trim();
    }

    private static string HashToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(hash);
    }
}
