using AutoParts.Api.Common.Options;
using AutoParts.Business.Features.Identity.Interfaces;
using AutoParts.Core.Entities.Identity;
using AutoParts.Core.Enums;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AutoParts.Api.Services.Bootstrap;

public class AdminBootstrapService : IAdminBootstrapService
{
    private readonly AdminBootstrapOptions _options;
    private readonly IWebHostEnvironment _environment;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<AdminBootstrapService> _logger;

    public AdminBootstrapService(
        IOptions<AdminBootstrapOptions> options,
        IWebHostEnvironment environment,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ILogger<AdminBootstrapService> logger)
    {
        _options = options.Value;
        _environment = environment;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task BootstrapAsync(CancellationToken cancellationToken = default)
    {
        if (!_environment.IsDevelopment())
        {
            _logger.LogInformation("Admin bootstrap skipped outside Development environment.");
            return;
        }

        if (!_options.Enabled)
        {
            _logger.LogInformation("Admin bootstrap is disabled.");
            return;
        }

        var validationErrors = ValidateOptions(out var role);
        if (validationErrors.Count > 0)
        {
            _logger.LogWarning(
                "Admin bootstrap is enabled but configuration is invalid: {Errors}.",
                string.Join("; ", validationErrors));

            return;
        }

        var normalizedEmail = NormalizeEmail(_options.Email)!;
        var existingUser = await _unitOfWork.Repository<AppUser>()
            .Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user => user.NormalizedEmail == normalizedEmail,
                cancellationToken);

        if (existingUser is not null)
        {
            _logger.LogInformation("Admin bootstrap skipped because a user with the configured email already exists.");
            return;
        }

        var user = new AppUser
        {
            FullName = string.IsNullOrWhiteSpace(_options.FullName)
                ? "System Administrator"
                : _options.FullName.Trim(),
            Email = _options.Email.Trim(),
            NormalizedEmail = normalizedEmail,
            PhoneNumber = NormalizePhone(_options.PhoneNumber),
            NormalizedPhoneNumber = NormalizePhone(_options.PhoneNumber),
            PasswordHash = _passwordHasher.HashPassword(_options.Password),
            Role = role,
            AuthProviderType = AuthProviderType.EmailPassword,
            IsActive = true,
            IsBanned = false,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Repository<AppUser>().AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Development admin bootstrap created an admin user with role {Role}.", role);
    }

    private List<string> ValidateOptions(out UserRoleType role)
    {
        var errors = new List<string>();
        role = UserRoleType.SuperAdmin;

        if (string.IsNullOrWhiteSpace(_options.Email))
            errors.Add("Email is required");

        if (string.IsNullOrWhiteSpace(_options.Password))
        {
            errors.Add("Password is required");
        }
        else if (_options.Password.Length < 8)
        {
            errors.Add("Password must be at least 8 characters");
        }

        if (!Enum.TryParse(_options.Role, ignoreCase: true, out role) ||
            (role != UserRoleType.Admin && role != UserRoleType.SuperAdmin))
        {
            errors.Add("Role must be Admin or SuperAdmin");
            role = UserRoleType.SuperAdmin;
        }

        return errors;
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
}
