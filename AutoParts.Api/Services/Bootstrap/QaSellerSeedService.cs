using AutoParts.Api.Common.Options;
using AutoParts.Business.Features.Identity.Interfaces;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Identity;
using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Enums;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AutoParts.Api.Services.Bootstrap;

public class QaSellerSeedService : IQaSellerSeedService
{
    private const string ListingSlug = "qa-stage-22a-seller-listing";

    private readonly QaSellerSeedOptions _options;
    private readonly IWebHostEnvironment _environment;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<QaSellerSeedService> _logger;

    public QaSellerSeedService(
        IOptions<QaSellerSeedOptions> options,
        IWebHostEnvironment environment,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ILogger<QaSellerSeedService> logger)
    {
        _options = options.Value;
        _environment = environment;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!_environment.IsDevelopment())
        {
            _logger.LogInformation("QA seller seed skipped outside Development environment.");
            return;
        }

        if (!_options.Enabled)
        {
            _logger.LogInformation("QA seller seed is disabled.");
            return;
        }

        if (string.IsNullOrWhiteSpace(_options.Password))
        {
            _logger.LogWarning("QA seller seed skipped because QaSellerSeed:Password is empty.");
            return;
        }

        var email = NormalizeEmail(_options.Email);
        if (string.IsNullOrWhiteSpace(email))
        {
            _logger.LogWarning("QA seller seed skipped because email is empty.");
            return;
        }

        if (!email.EndsWith("@autoparts.local", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("QA seller seed skipped because email must use the autoparts.local test domain.");
            return;
        }

        var user = await EnsureUserAsync(email, cancellationToken);
        var profile = await EnsureSellerProfileAsync(user, cancellationToken);
        await EnsureWorkingHoursAsync(profile, cancellationToken);
        await EnsureListingAsync(user, profile, cancellationToken);

        _logger.LogInformation(
            "QA seller seed completed for {Email} / {Slug}.",
            _options.Email,
            _options.Slug);
    }

    private async Task<AppUser> EnsureUserAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Repository<AppUser>()
            .Query()
            .FirstOrDefaultAsync(
                item => item.Email == _options.Email ||
                    item.NormalizedEmail == normalizedEmail ||
                    item.NormalizedEmail == normalizedEmail.ToUpper(),
                cancellationToken);

        if (user is null)
        {
            user = new AppUser
            {
                FullName = _options.FullName.Trim(),
                Email = _options.Email.Trim(),
                NormalizedEmail = normalizedEmail,
                IsEmailVerified = true,
                PhoneNumber = "+994501122334",
                NormalizedPhoneNumber = "994501122334",
                IsPhoneVerified = true,
                PasswordHash = _passwordHasher.HashPassword(_options.Password),
                Role = UserRoleType.Seller,
                AuthProviderType = AuthProviderType.EmailPassword,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<AppUser>().AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return user;
        }

        if (user.Email == _options.Email &&
            string.Equals(user.Email, _options.Email, StringComparison.OrdinalIgnoreCase))
        {
            user.Email = _options.Email.Trim();
            user.NormalizedEmail = normalizedEmail;
            user.Role = UserRoleType.Seller;
            user.IsActive = true;
            user.IsBanned = false;
            user.IsEmailVerified = true;
            user.PasswordHash = _passwordHasher.HashPassword(_options.Password);
            user.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Repository<AppUser>().Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return user;
    }

    private async Task<SellerProfile> EnsureSellerProfileAsync(AppUser user, CancellationToken cancellationToken)
    {
        var profile = await _unitOfWork.Repository<SellerProfile>()
            .Query()
            .FirstOrDefaultAsync(item => item.Slug == _options.Slug, cancellationToken);

        var profileTypeId = await GetRequiredIdAsync<SellerProfileType>(
            query => query.Where(item => item.Code == "store").Select(item => item.Id),
            "store seller profile type",
            cancellationToken);

        var cityId = await GetRequiredIdAsync<City>(
            query => query.OrderBy(item => item.DisplayOrder).Select(item => item.Id),
            "city",
            cancellationToken);

        if (profile is null)
        {
            profile = new SellerProfile
            {
                OwnerUserId = user.Id,
                SellerProfileTypeId = profileTypeId,
                Name = _options.StoreName.Trim(),
                Slug = _options.Slug.Trim(),
                Description = "Development-only QA seller for authenticated seller flow verification.",
                PhoneNumber = "+994501122334",
                WhatsAppNumber = "+994501122334",
                Email = _options.Email.Trim(),
                CityId = cityId,
                AddressLine = "QA verification address",
                Status = ModerationStatus.Approved,
                IsVerified = true,
                IsActive = true,
                ApprovedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<SellerProfile>().AddAsync(profile, cancellationToken);
        }
        else if (profile.OwnerUserId == user.Id || profile.Email == _options.Email)
        {
            profile.OwnerUserId = user.Id;
            profile.SellerProfileTypeId = profileTypeId;
            profile.Name = _options.StoreName.Trim();
            profile.Email = _options.Email.Trim();
            profile.PhoneNumber = "+994501122334";
            profile.WhatsAppNumber = "+994501122334";
            profile.CityId ??= cityId;
            profile.Status = ModerationStatus.Approved;
            profile.IsVerified = true;
            profile.IsActive = true;
            profile.ApprovedAt ??= DateTime.UtcNow;
            profile.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Repository<SellerProfile>().Update(profile);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return profile;
    }

    private async Task EnsureWorkingHoursAsync(SellerProfile profile, CancellationToken cancellationToken)
    {
        var hasHours = await _unitOfWork.Repository<SellerWorkingHour>()
            .Query()
            .AnyAsync(item => item.SellerProfileId == profile.Id, cancellationToken);

        if (hasHours)
            return;

        for (var day = 1; day <= 7; day++)
        {
            await _unitOfWork.Repository<SellerWorkingHour>().AddAsync(
                new SellerWorkingHour
                {
                    SellerProfileId = profile.Id,
                    DayOfWeek = day,
                    OpensAt = new TimeSpan(9, 0, 0),
                    ClosesAt = new TimeSpan(18, 0, 0),
                    IsClosed = false,
                    CreatedAt = DateTime.UtcNow
                },
                cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureListingAsync(
        AppUser user,
        SellerProfile profile,
        CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.Repository<Listing>()
            .Query()
            .AnyAsync(item => item.Slug == ListingSlug, cancellationToken);

        if (exists)
            return;

        var currencyId = await GetRequiredIdAsync<Currency>(
            query => query.Where(item => item.Code == "AZN").Select(item => item.Id),
            "AZN currency",
            cancellationToken);
        var categoryId = await GetRequiredIdAsync<PartCategory>(
            query => query.OrderBy(item => item.DisplayOrder).Select(item => item.Id),
            "part category",
            cancellationToken);
        var cityId = profile.CityId ?? await GetRequiredIdAsync<City>(
            query => query.OrderBy(item => item.DisplayOrder).Select(item => item.Id),
            "city",
            cancellationToken);

        var listing = new Listing
        {
            OwnerUserId = user.Id,
            SellerProfileId = profile.Id,
            Title = "QA Stage 22A seller listing",
            Slug = ListingSlug,
            Description = "Development-only approved listing for seller promotion flow verification.",
            PartName = "QA test part",
            Price = 25,
            CurrencyId = currencyId,
            CityId = cityId,
            PartCategoryId = categoryId,
            Status = ListingStatus.Approved,
            IsGuestListing = false,
            ApprovedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(30),
            CreatedAt = DateTime.UtcNow,
            Contact = new ListingContact
            {
                ContactName = _options.StoreName.Trim(),
                PhoneNumber = "+994501122334",
                WhatsAppNumber = "+994501122334",
                Email = _options.Email.Trim(),
                CreatedAt = DateTime.UtcNow
            }
        };

        await _unitOfWork.Repository<Listing>().AddAsync(listing, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<int> GetRequiredIdAsync<TEntity>(
        Func<IQueryable<TEntity>, IQueryable<int>> selector,
        string name,
        CancellationToken cancellationToken)
        where TEntity : class
    {
        var id = await selector(_unitOfWork.Repository<TEntity>().Query())
            .FirstOrDefaultAsync(cancellationToken);

        if (id <= 0)
            throw new InvalidOperationException($"QA seller seed requires an existing {name}.");

        return id;
    }

    private static string NormalizeEmail(string? email)
    {
        return email?.Trim().ToLowerInvariant() ?? string.Empty;
    }
}
