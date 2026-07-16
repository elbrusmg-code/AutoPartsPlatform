using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Monetization.Dtos;
using AutoParts.Business.Features.Monetization.Interfaces;
using AutoParts.Business.Features.Monetization.Mappings;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Admin;
using AutoParts.Core.Entities.Payments;
using AutoParts.Core.Entities.Promotions;
using AutoParts.Core.Enums;
using AutoParts.Data.Repositories.Interfaces;
using AutoParts.Data.Context;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Monetization.Services;

public class MonetizationService : IMonetizationService
{
    private const string ManualBumpCreditType = "ManualListingBump";
    private const string PaidPromotionsUnavailableMessage =
        "Bu promosiya paketi hələ ödəniş sistemi aktiv olmadığı üçün əlçatan deyil.";

    private static readonly HashSet<string> AllowedPaymentStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "pending",
        "paid",
        "failed",
        "cancelled",
        "refunded"
    };

    private readonly IPromotionRepository _promotionRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IListingRepository _listingRepository;
    private readonly ISellerRepository _sellerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBusinessLocalizer _localizer;
    private readonly AutoPartsDbContext _dbContext;

    public MonetizationService(
        IPromotionRepository promotionRepository,
        IPaymentRepository paymentRepository,
        IListingRepository listingRepository,
        ISellerRepository sellerRepository,
        IUnitOfWork unitOfWork,
        IBusinessLocalizer localizer,
        AutoPartsDbContext dbContext)
    {
        _promotionRepository = promotionRepository;
        _paymentRepository = paymentRepository;
        _listingRepository = listingRepository;
        _sellerRepository = sellerRepository;
        _unitOfWork = unitOfWork;
        _localizer = localizer;
        _dbContext = dbContext;
    }

    public async Task<ServiceResult<List<PromotionPackageDto>>> GetPromotionPackagesAsync(
        CancellationToken cancellationToken = default)
    {
        var packages = await _promotionRepository.GetActivePackagesAsync(cancellationToken);

        return ServiceResult<List<PromotionPackageDto>>.Success(
            packages.Select(package => package.ToDto()).ToList(),
            _localizer["PromotionPackages.Loaded"]);
    }

    public async Task<ServiceResult<List<PromotionPackageDto>>> GetAdminPromotionPackagesAsync(
        CancellationToken cancellationToken = default)
    {
        var packages = await _unitOfWork.Repository<PromotionPackage>().Query()
            .AsNoTracking().Include(x=>x.Plans).OrderBy(x => x.DisplayPriority).ThenBy(x => x.DisplayOrder).ThenBy(x => x.Name)
            .ToListAsync(cancellationToken);
        return ServiceResult<List<PromotionPackageDto>>.Success(packages.Select(x => x.ToDto()).ToList());
    }

    public async Task<ServiceResult<PromotionPackageDto>> GetAdminPromotionPackageAsync(
        int id, CancellationToken cancellationToken = default)
    {
        var package = await _unitOfWork.Repository<PromotionPackage>().Query().AsNoTracking()
            .Include(x=>x.Plans)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return package is null
            ? ServiceResult<PromotionPackageDto>.Failure("Promosiya paketi tapılmadı.")
            : ServiceResult<PromotionPackageDto>.Success(package.ToDto());
    }

    public Task<ServiceResult<PromotionPackageDto>> CreatePromotionPackageAsync(
        UpsertPromotionPackageRequest request, CancellationToken cancellationToken = default) =>
        SavePromotionPackageAsync(null, request, cancellationToken);

    public Task<ServiceResult<PromotionPackageDto>> UpdatePromotionPackageAsync(
        int id, UpsertPromotionPackageRequest request, CancellationToken cancellationToken = default) =>
        SavePromotionPackageAsync(id, request, cancellationToken);

    public async Task<ServiceResult<PromotionPackageDto>> ChangePromotionPackageStatusAsync(
        int id, ChangePromotionPackageStatusRequest request, CancellationToken cancellationToken = default)
    {
        var package = await _unitOfWork.Repository<PromotionPackage>().Query()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (package is null) return ServiceResult<PromotionPackageDto>.Failure("Promosiya paketi tapılmadı.");
        package.IsActive = request.IsActive;
        package.UpdatedByUserId = request.AdminUserId;
        _unitOfWork.Repository<PromotionPackage>().Update(package);
        await AddPackageAdminLogAsync(package, request.AdminUserId, request.IsActive ? "promotion_package_activated" : "promotion_package_deactivated", cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ServiceResult<PromotionPackageDto>.Success(package.ToDto());
    }

    public async Task<ServiceResult<PromotionPackagePlanDto>> SavePromotionPackagePlanAsync(int packageId,int? planId,UpsertPromotionPackagePlanRequest r,CancellationToken ct=default)
    {
        if(string.IsNullOrWhiteSpace(r.Label)||string.IsNullOrWhiteSpace(r.Code)||r.Price<0||r.CurrencyId<=0)return ServiceResult<PromotionPackagePlanDto>.Failure("Plan adı, kodu və valyutası düzgün qeyd olunmalıdır.");
        if(await _dbContext.PromotionPackagePlans.AsNoTracking().AnyAsync(x=>x.Code==r.Code.Trim().ToLowerInvariant()&&(!planId.HasValue||x.Id!=planId),ct))return ServiceResult<PromotionPackagePlanDto>.Failure("Plan kodu artıq mövcuddur.");
        if(!await _dbContext.PromotionPackages.AnyAsync(x=>x.Id==packageId&&x.IsActive,ct))return ServiceResult<PromotionPackagePlanDto>.Failure("Paket tapılmadı.");
        var plan=planId.HasValue?await _dbContext.PromotionPackagePlans.FirstOrDefaultAsync(x=>x.Id==planId&&x.PromotionPackageId==packageId,ct):new PromotionPackagePlan{PromotionPackageId=packageId};
        if(plan is null)return ServiceResult<PromotionPackagePlanDto>.Failure("Plan tapılmadı.");
        plan.Label=r.Label.Trim();plan.Code=r.Code.Trim().ToLowerInvariant();plan.Price=r.Price;plan.CurrencyId=r.CurrencyId;plan.DurationDays=r.DurationDays;plan.ManualBumpCreditAmount=r.ManualBumpCreditAmount;plan.AutoBumpIntervalMinutes=r.AutoBumpIntervalMinutes;plan.AutoBumpMaxCount=r.AutoBumpMaxCount;plan.EnablesVip=r.EnablesVip;plan.EnablesPremium=r.EnablesPremium;plan.EnablesSearchBoost=r.EnablesSearchBoost;plan.MakesFeatured=r.MakesFeatured;plan.HighlightsListing=r.HighlightsListing;plan.IsPopular=r.IsPopular;plan.IsRecommended=r.IsRecommended;plan.DisplayOrder=r.DisplayOrder;plan.IsActive=r.IsActive;plan.Notes=r.Notes?.Trim();plan.UpdatedByUserId=r.AdminUserId;
        if(!planId.HasValue)_dbContext.PromotionPackagePlans.Add(plan);await _dbContext.SaveChangesAsync(ct);return ServiceResult<PromotionPackagePlanDto>.Success(plan.ToDto());
    }

    public async Task<ServiceResult<PromotionPackagePlanDto>> ArchivePromotionPackagePlanAsync(int packageId,int planId,int adminUserId,CancellationToken ct=default)
    {
        var plan=await _dbContext.PromotionPackagePlans.FirstOrDefaultAsync(x=>x.Id==planId&&x.PromotionPackageId==packageId,ct);if(plan is null)return ServiceResult<PromotionPackagePlanDto>.Failure("Plan tapılmadı.");plan.IsActive=false;plan.IsDeleted=true;plan.DeletedAt=DateTime.UtcNow;plan.DeletedByUserId=adminUserId;await _dbContext.SaveChangesAsync(ct);return ServiceResult<PromotionPackagePlanDto>.Success(plan.ToDto());
    }

    private async Task<ServiceResult<PromotionPackageDto>> SavePromotionPackageAsync(
        int? id, UpsertPromotionPackageRequest request, CancellationToken cancellationToken)
    {
        var errors = ValidatePromotionPackage(request);
        if (errors.Count > 0) return ServiceResult<PromotionPackageDto>.Failure(errors);

        var code = request.Code.Trim().ToLowerInvariant();
        var duplicate = await _unitOfWork.Repository<PromotionPackage>().Query().AsNoTracking()
            .AnyAsync(x => x.Code == code && (!id.HasValue || x.Id != id.Value), cancellationToken);
        if (duplicate) return ServiceResult<PromotionPackageDto>.Failure("Paket kodu artıq mövcuddur.");

        var package = id.HasValue
            ? await _unitOfWork.Repository<PromotionPackage>().Query().FirstOrDefaultAsync(x => x.Id == id.Value, cancellationToken)
            : new PromotionPackage();
        if (package is null) return ServiceResult<PromotionPackageDto>.Failure("Promosiya paketi tapılmadı.");

        package.Code = code;
        package.Name = request.Name.Trim();
        package.Description = request.Description?.Trim();
        package.PackageType = NormalizePackageType(request.PackageType);
        package.PromotionTypeCode = package.PackageType;
        package.TargetType = NormalizeTargetType(request.TargetType);
        package.Price = request.Price;
        package.FuturePrice = request.FuturePrice;
        package.IsFreeCurrently = request.IsFreeCurrently;
        package.CurrencyId = request.CurrencyId;
        package.DurationDays = request.DurationDays;
        package.ManualBumpCreditAmount = request.ManualBumpCreditAmount;
        package.AutoBumpIntervalMinutes = request.AutoBumpIntervalMinutes;
        package.AutoBumpMaxCount = request.AutoBumpMaxCount;
        package.EnablesVip = request.EnablesVip;
        package.EnablesPremium = request.EnablesPremium;
        package.EnablesSearchBoost = request.EnablesSearchBoost;
        package.MakesVip = request.EnablesVip;
        package.MakesFeatured = request.MakesFeatured;
        package.HighlightsListing = request.HighlightsListing;
        package.MovesToTop = request.MovesToTop || request.EnablesSearchBoost;
        package.DisplayPriority = request.DisplayPriority;
        package.DisplayOrder = request.DisplayPriority;
        package.AllowedSellerType = request.AllowedSellerType?.Trim();
        package.Notes = request.Notes?.Trim();
        package.IsActive = request.IsActive;
        package.UpdatedByUserId = request.AdminUserId;

        if (!id.HasValue) await _unitOfWork.Repository<PromotionPackage>().AddAsync(package, cancellationToken);
        else _unitOfWork.Repository<PromotionPackage>().Update(package);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await AddPackageAdminLogAsync(package, request.AdminUserId, id.HasValue ? "promotion_package_updated" : "promotion_package_created", cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ServiceResult<PromotionPackageDto>.Success(package.ToDto());
    }

    private async Task AddPackageAdminLogAsync(PromotionPackage package, int adminUserId, string action, CancellationToken cancellationToken)
    {
        await _unitOfWork.Repository<AdminActionLog>().AddAsync(new AdminActionLog
        {
            AdminUserId = adminUserId,
            ActionCode = action,
            TargetEntityName = nameof(PromotionPackage),
            TargetEntityId = package.Id,
            Description = $"{package.Code} ({package.Name})"
        }, cancellationToken);
    }

    private static List<string> ValidatePromotionPackage(UpsertPromotionPackageRequest request)
    {
        var errors = new List<string>();
        var type = NormalizePackageType(request.PackageType);
        var target = NormalizeTargetType(request.TargetType);
        var allowedTypes = new[] { "ManualBump", "AutoBump", "Vip", "Premium", "Featured", "SearchBoost", "StorePremium", "SellerPlan" };
        var allowedTargets = new[] { "listing", "seller", "store" };
        if (string.IsNullOrWhiteSpace(request.Code) || request.Code.Trim().Length > 100) errors.Add("Paket kodu tələb olunur və 100 simvoldan uzun ola bilməz.");
        if (string.IsNullOrWhiteSpace(request.Name)) errors.Add("Paket adı tələb olunur.");
        if (!allowedTypes.Contains(type)) errors.Add("Paket tipi yanlışdır.");
        if (!allowedTargets.Contains(target)) errors.Add("Hədəf tipi yanlışdır.");
        if (request.Price < 0 || request.FuturePrice < 0) errors.Add("Qiymət mənfi ola bilməz.");
        if (request.CurrencyId <= 0) errors.Add("Valyuta tələb olunur.");
        // Purchasable values belong to PromotionPackagePlan. Legacy package
        // fields remain optional only for backward-compatible reads.
        if (type is "ManualBump" or "AutoBump" or "Vip" or "Premium" or "Featured" or "SearchBoost" && target != "listing") errors.Add("Bu paket tipi yalnız Listing hədəfi üçün istifadə edilə bilər.");
        if (type == "StorePremium" && target != "store") errors.Add("StorePremium paketi Store hədəfi tələb edir.");
        if (type == "SellerPlan" && target != "seller") errors.Add("SellerPlan paketi Seller hədəfi tələb edir.");
        return errors;
    }

    private static string NormalizePackageType(string value) => value.Trim().ToLowerInvariant() switch
    {
        "manualbump" => "ManualBump", "autobump" => "AutoBump", "vip" => "Vip", "premium" => "Premium",
        "featured" => "Featured", "searchboost" => "SearchBoost", "storepremium" => "StorePremium", "sellerplan" => "SellerPlan", _ => value.Trim()
    };

    private static string NormalizeTargetType(string value) => value.Trim().ToLowerInvariant() switch
    { "listing" => "listing", "seller" or "seller_profile" => "seller", "store" => "store", _ => value.Trim().ToLowerInvariant() };

    public async Task<ServiceResult<PromotionCreditsDto>> GetMyPromotionCreditsAsync(
        int userId, CancellationToken cancellationToken = default)
    {
        var sellerIds = await _dbContext.SellerProfiles.AsNoTracking()
            .Where(x => x.OwnerUserId == userId).Select(x => x.Id).ToListAsync(cancellationToken);
        var accounts = await _dbContext.PromotionCreditAccounts.AsNoTracking()
            .Where(x => x.CreditType == "ManualListingBump" &&
                (x.OwnerUserId == userId || (x.SellerProfileId.HasValue && sellerIds.Contains(x.SellerProfileId.Value))))
            .ToListAsync(cancellationToken);
        var accountIds = accounts.Select(x => x.Id).ToArray();
        var recent = await _dbContext.PromotionCreditLedgerEntries.AsNoTracking()
            .Where(x => accountIds.Contains(x.PromotionCreditAccountId))
            .OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id).Take(20)
            .Select(x => new PromotionCreditLedgerEntryDto
            {
                Id = x.Id, EntryType = x.EntryType, QuantitySigned = x.QuantitySigned,
                BalanceAfter = x.BalanceAfter, ListingId = x.ListingId, Reason = x.Reason, CreatedAt = x.CreatedAt
            }).ToListAsync(cancellationToken);
        return ServiceResult<PromotionCreditsDto>.Success(new PromotionCreditsDto
        {
            ManualListingBumpBalance = accounts.Sum(x => x.Balance), RecentLedgerEntries = recent
        });
    }

    public async Task<ServiceResult<ManualBumpResultDto>> ManualBumpListingAsync(
        int listingId, int userId, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey) || idempotencyKey.Trim().Length > 150)
            return ServiceResult<ManualBumpResultDto>.Failure("Etibarlı Idempotency-Key tələb olunur.");
        idempotencyKey = idempotencyKey.Trim();

        var replay = await GetManualBumpReplayAsync(listingId, userId, idempotencyKey, cancellationToken);
        if (replay is not null) return ServiceResult<ManualBumpResultDto>.Success(replay);
        if (await _dbContext.PromotionBumpEvents.AsNoTracking().AnyAsync(x => x.IdempotencyKey == idempotencyKey, cancellationToken))
            return ServiceResult<ManualBumpResultDto>.Failure("Idempotency-Key başqa əməliyyat üçün artıq istifadə olunub.");

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        var listing = await _dbContext.Listings.FirstOrDefaultAsync(x => x.Id == listingId, cancellationToken);
        if (listing is null || listing.OwnerUserId != userId)
            return ServiceResult<ManualBumpResultDto>.Failure("Elan tapılmadı.");
        var now = DateTime.UtcNow;
        if (listing.Status != ListingStatus.Approved || (listing.ExpiresAt.HasValue && listing.ExpiresAt <= now))
            return ServiceResult<ManualBumpResultDto>.Failure("Yalnız aktiv və təsdiqlənmiş elan irəli çəkilə bilər.");

        PromotionCreditAccount? account;
        if (listing.SellerProfileId.HasValue)
        {
            account = await _dbContext.PromotionCreditAccounts
                .FromSqlInterpolated($"SELECT *, xmin FROM \"PromotionCreditAccounts\" WHERE \"SellerProfileId\" = {listing.SellerProfileId.Value} AND \"CreditType\" = {ManualBumpCreditType} FOR UPDATE")
                .SingleOrDefaultAsync(cancellationToken);
        }
        else
        {
            account = await _dbContext.PromotionCreditAccounts
                .FromSqlInterpolated($"SELECT *, xmin FROM \"PromotionCreditAccounts\" WHERE \"OwnerUserId\" = {userId} AND \"SellerProfileId\" IS NULL AND \"CreditType\" = {ManualBumpCreditType} FOR UPDATE")
                .SingleOrDefaultAsync(cancellationToken);
        }

        replay = await GetManualBumpReplayAsync(listingId, userId, idempotencyKey, cancellationToken);
        if (replay is not null) return ServiceResult<ManualBumpResultDto>.Success(replay);
        if (await _dbContext.PromotionBumpEvents.AsNoTracking().AnyAsync(x => x.IdempotencyKey == idempotencyKey, cancellationToken))
            return ServiceResult<ManualBumpResultDto>.Failure("Idempotency-Key başqa əməliyyat üçün artıq istifadə olunub.");
        if (account is null || account.Balance <= 0)
            return ServiceResult<ManualBumpResultDto>.Failure("İrəli çəkmə haqqınız yoxdur. Paket alın və ya admin test krediti əlavə etsin.");

        var previous = listing.LastBumpedAt;
        account.Balance--;
        var ledger = new PromotionCreditLedgerEntry
        {
            PromotionCreditAccountId = account.Id, EntryType = "Consume", QuantitySigned = -1,
            BalanceAfter = account.Balance, ListingId = listing.Id, IdempotencyKey = idempotencyKey,
            ActorUserId = userId, Reason = "Manual listing bump", CreatedAt = now
        };
        _dbContext.PromotionCreditLedgerEntries.Add(ledger);
        listing.LastBumpedAt = now;
        await _dbContext.SaveChangesAsync(cancellationToken);
        var bumpEvent = new PromotionBumpEvent
        {
            ListingId = listing.Id, PromotionCreditAccountId = account.Id,
            PromotionCreditLedgerEntryId = ledger.Id, Source = "Manual", BumpedAt = now,
            PreviousLastBumpedAt = previous, NewLastBumpedAt = now, IdempotencyKey = idempotencyKey,
            ActorUserId = userId, SellerProfileId = listing.SellerProfileId, Outcome = "Succeeded", CreatedAt = now
        };
        _dbContext.PromotionBumpEvents.Add(bumpEvent);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return ServiceResult<ManualBumpResultDto>.Success(new ManualBumpResultDto
        {
            ListingId = listing.Id, RemainingBalance = account.Balance, LastBumpedAt = now, BumpEventId = bumpEvent.Id
        });
    }

    public async Task<ServiceResult<PromotionCreditGrantResultDto>> GrantPromotionCreditsAsync(
        AdminGrantPromotionCreditsRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Quantity <= 0) return ServiceResult<PromotionCreditGrantResultDto>.Failure("Kredit sayı 0-dan böyük olmalıdır.");
        if (request.CreditType != "ManualListingBump") return ServiceResult<PromotionCreditGrantResultDto>.Failure("Kredit tipi yanlışdır.");
        if (request.UserId.HasValue == request.SellerProfileId.HasValue) return ServiceResult<PromotionCreditGrantResultDto>.Failure("Yalnız userId və ya sellerProfileId-dən biri verilməlidir.");
        if (string.IsNullOrWhiteSpace(request.Reason)) return ServiceResult<PromotionCreditGrantResultDto>.Failure("Səbəb tələb olunur.");
        var key = string.IsNullOrWhiteSpace(request.IdempotencyKey) ? null : request.IdempotencyKey.Trim();
        if (key?.Length > 150) return ServiceResult<PromotionCreditGrantResultDto>.Failure("Idempotency key çox uzundur.");

        if (key is not null)
        {
            var prior = await _dbContext.PromotionCreditLedgerEntries.AsNoTracking().Include(x => x.PromotionCreditAccount).FirstOrDefaultAsync(x => x.IdempotencyKey == key, cancellationToken);
            if (prior is not null)
            {
                var sameTarget = prior.EntryType == "Grant" && prior.PromotionCreditAccount.OwnerUserId == request.UserId && prior.PromotionCreditAccount.SellerProfileId == request.SellerProfileId;
                if (!sameTarget) return ServiceResult<PromotionCreditGrantResultDto>.Failure("Idempotency key başqa kredit əməliyyatı üçün istifadə olunub.");
                return ServiceResult<PromotionCreditGrantResultDto>.Success(new PromotionCreditGrantResultDto { AccountId = prior.PromotionCreditAccountId, Balance = prior.BalanceAfter, LedgerEntryId = prior.Id, WasIdempotentReplay = true });
            }
        }
        if (request.SellerProfileId.HasValue && !await _dbContext.SellerProfiles.AnyAsync(x => x.Id == request.SellerProfileId.Value, cancellationToken))
            return ServiceResult<PromotionCreditGrantResultDto>.Failure("Satıcı profili tapılmadı.");
        if (request.UserId.HasValue && !await _dbContext.AppUsers.AnyAsync(x => x.Id == request.UserId.Value, cancellationToken))
            return ServiceResult<PromotionCreditGrantResultDto>.Failure("İstifadəçi tapılmadı.");

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        PromotionCreditAccount? account;
        if (request.SellerProfileId.HasValue)
            account = await _dbContext.PromotionCreditAccounts.FromSqlInterpolated($"SELECT *, xmin FROM \"PromotionCreditAccounts\" WHERE \"SellerProfileId\" = {request.SellerProfileId.Value} AND \"CreditType\" = {ManualBumpCreditType} FOR UPDATE").SingleOrDefaultAsync(cancellationToken);
        else
            account = await _dbContext.PromotionCreditAccounts.FromSqlInterpolated($"SELECT *, xmin FROM \"PromotionCreditAccounts\" WHERE \"OwnerUserId\" = {request.UserId!.Value} AND \"SellerProfileId\" IS NULL AND \"CreditType\" = {ManualBumpCreditType} FOR UPDATE").SingleOrDefaultAsync(cancellationToken);
        if (account is null)
        {
            account = new PromotionCreditAccount { OwnerUserId = request.UserId, SellerProfileId = request.SellerProfileId, CreditType = "ManualListingBump", Balance = 0 };
            _dbContext.PromotionCreditAccounts.Add(account);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        account.Balance += request.Quantity;
        var ledger = new PromotionCreditLedgerEntry
        {
            PromotionCreditAccountId = account.Id, EntryType = "Grant", QuantitySigned = request.Quantity,
            BalanceAfter = account.Balance, IdempotencyKey = key, ActorUserId = request.AdminUserId,
            AdminUserId = request.AdminUserId, Reason = request.Reason.Trim(), CreatedAt = DateTime.UtcNow
        };
        _dbContext.PromotionCreditLedgerEntries.Add(ledger);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _dbContext.AdminActionLogs.Add(new AdminActionLog
        {
            AdminUserId = request.AdminUserId, ActionCode = "promotion_credits_granted",
            TargetEntityName = nameof(PromotionCreditAccount), TargetEntityId = account.Id,
            Description = $"Granted {request.Quantity} ManualListingBump credits. Balance: {account.Balance}.", Reason = request.Reason.Trim()
        });
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return ServiceResult<PromotionCreditGrantResultDto>.Success(new PromotionCreditGrantResultDto { AccountId = account.Id, Balance = account.Balance, LedgerEntryId = ledger.Id });
    }

    private async Task<ManualBumpResultDto?> GetManualBumpReplayAsync(int listingId, int userId, string key, CancellationToken cancellationToken)
    {
        var existing = await _dbContext.PromotionBumpEvents.AsNoTracking()
            .Include(x => x.PromotionCreditLedgerEntry)
            .FirstOrDefaultAsync(x => x.IdempotencyKey == key, cancellationToken);
        if (existing is null || existing.ListingId != listingId || existing.ActorUserId != userId) return null;
        return new ManualBumpResultDto
        {
            ListingId = existing.ListingId, RemainingBalance = existing.PromotionCreditLedgerEntry?.BalanceAfter ?? 0,
            LastBumpedAt = existing.NewLastBumpedAt, BumpEventId = existing.Id, WasIdempotentReplay = true
        };
    }

    public async Task<ServiceResult<ListingPromotionDto>> CreateListingPromotionAsync(
        CreateListingPromotionRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateListingPromotionRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<ListingPromotionDto>.Failure(validationErrors);

        var listing = await _listingRepository.GetDetailByIdAsync(request.ListingId, cancellationToken);
        if (listing is null)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.ListingNotFound"]);

        if (!listing.OwnerUserId.HasValue || listing.OwnerUserId.Value != request.UserId)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.ListingNotFound"]);

        if (!IsPublicListing(listing))
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.ListingNotFound"]);

        var now = DateTime.UtcNow;

        // Block if there is already a pending or still-active promotion for this listing.
        var existingActive = await _unitOfWork.Repository<ListingPromotion>()
            .Query()
            .AsNoTracking()
            .AnyAsync(
                p => p.ListingId == request.ListingId &&
                     (p.PromotionStatus == "Pending" ||
                         (p.PromotionStatus == "Active" && p.IsActive && p.EndsAt > now)),
                cancellationToken);

        if (existingActive)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.AlreadyActive"]);

        var package = await GetActivePackageAsync(request.PromotionPackageId, cancellationToken);
        if (package is null)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["PromotionPackages.NotFound"]);

        if (!string.Equals(package.TargetType, "listing", StringComparison.OrdinalIgnoreCase))
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["PromotionPackages.NotFound"]);

        if (!CanRequestWithoutPayment(package))
            return ServiceResult<ListingPromotionDto>.Failure(PaidPromotionsUnavailableMessage);

        try
        {
            var promotion = new ListingPromotion
            {
                ListingId = request.ListingId,
                PromotionPackageId = request.PromotionPackageId,
                PromotionStatus = "Pending",
                IsActive = false,
                IsFree = package.IsFreeCurrently,
                RequestedByUserId = request.UserId
            };

            await _unitOfWork.Repository<ListingPromotion>().AddAsync(promotion, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            promotion.PromotionPackage = package;
            promotion.Listing = listing;

            return ServiceResult<ListingPromotionDto>.Success(
                promotion.ToDto(),
                _localizer["ListingPromotions.Created"]);
        }
        catch
        {
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<List<ListingPromotionDto>>> GetMyListingPromotionsAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (listingId <= 0 || userId <= 0)
            return ServiceResult<List<ListingPromotionDto>>.Success(
                new List<ListingPromotionDto>(), _localizer["ListingPromotions.Loaded"]);

        // Verify ownership
        var ownerCheck = await _listingRepository.GetQueryable()
            .AsNoTracking()
            .AnyAsync(l => l.Id == listingId && l.OwnerUserId == userId, cancellationToken);

        if (!ownerCheck)
            return ServiceResult<List<ListingPromotionDto>>.Failure(_localizer["ListingPromotions.ListingNotFound"]);

        var promotions = await _unitOfWork.Repository<ListingPromotion>()
            .Query()
            .AsNoTracking()
            .Include(p => p.PromotionPackage)
            .Include(p => p.Listing)
            .Where(p => p.ListingId == listingId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<ListingPromotionDto>>.Success(
            promotions.Select(p => p.ToDto()).ToList(),
            _localizer["ListingPromotions.Loaded"]);
    }

    public async Task<ServiceResult<ListingPromotionDto>> CancelListingPromotionAsync(
        int promotionId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (promotionId <= 0 || userId <= 0)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.NotFound"]);

        var promotion = await GetListingPromotionForMutationAsync(promotionId, cancellationToken);
        if (promotion is null)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.NotFound"]);

        // Verify ownership
        if (promotion.Listing?.OwnerUserId != userId)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.NotFound"]);

        if (promotion.PromotionStatus is not ("Pending" or "Active"))
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.CannotCancel"]);

        var now = DateTime.UtcNow;
        promotion.PromotionStatus = "Cancelled";
        promotion.IsActive = false;
        promotion.UpdatedAt = now;
        promotion.UpdatedByUserId = userId;

        await RecalculateListingPromotionFlagsAsync(
            promotion.Listing!,
            now,
            new[] { promotion.Id },
            cancellationToken);

        _unitOfWork.Repository<ListingPromotion>().Update(promotion);
        _unitOfWork.Repository<AutoParts.Core.Entities.Listings.Listing>().Update(promotion.Listing!);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<ListingPromotionDto>.Success(
            promotion.ToDto(),
            _localizer["ListingPromotions.Cancelled"]);
    }


    public async Task<ServiceResult<List<ListingPromotionDto>>> GetListingPromotionsAsync(
        string? status = null,
        string? type = null,
        int? listingId = null,
        int take = 100,
        CancellationToken cancellationToken = default)
    {
        take = NormalizeTake(take);

        var query = _unitOfWork.Repository<ListingPromotion>()
            .Query()
            .AsNoTracking()
            .Include(promotion => promotion.PromotionPackage)
            .Include(promotion => promotion.Listing)
                .ThenInclude(listing => listing.Currency)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = NormalizePromotionStatus(status);
            query = query.Where(p => p.PromotionStatus == normalizedStatus);
        }

        if (listingId.HasValue && listingId.Value > 0)
            query = query.Where(p => p.ListingId == listingId.Value);

        var promotions = await query
            .OrderByDescending(promotion => promotion.CreatedAt)
            .ThenByDescending(promotion => promotion.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

        // Optional type filter (post-query since type is resolved from package flags)
        var dtos = promotions.Select(p => p.ToDto()).ToList();

        if (!string.IsNullOrWhiteSpace(type))
            dtos = dtos.Where(d => string.Equals(d.Type, type.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        return ServiceResult<List<ListingPromotionDto>>.Success(
            dtos,
            _localizer["ListingPromotions.Loaded"]);
    }

    public async Task<ServiceResult<ListingPromotionDto>> CancelAdminListingPromotionAsync(
        int promotionId,
        int adminUserId,
        CancellationToken cancellationToken = default)
    {
        if (promotionId <= 0 || adminUserId <= 0)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.NotFound"]);

        var promotion = await GetListingPromotionForMutationAsync(promotionId, cancellationToken);
        if (promotion is null)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.NotFound"]);

        if (promotion.PromotionStatus is not ("Pending" or "Active"))
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.CannotCancel"]);

        var now = DateTime.UtcNow;
        promotion.PromotionStatus = "Cancelled";
        promotion.IsActive = false;
        promotion.UpdatedAt = now;
        promotion.UpdatedByUserId = adminUserId;

        await RecalculateListingPromotionFlagsAsync(
            promotion.Listing,
            now,
            new[] { promotion.Id },
            cancellationToken);

        _unitOfWork.Repository<ListingPromotion>().Update(promotion);
        _unitOfWork.Repository<AutoParts.Core.Entities.Listings.Listing>().Update(promotion.Listing);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<ListingPromotionDto>.Success(
            promotion.ToDto(),
            _localizer["ListingPromotions.Cancelled"]);
    }

    public async Task<ServiceResult<int>> MarkExpiredPromotionsAsync(
        CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        var expiredPromotions = await _unitOfWork.Repository<ListingPromotion>()
            .Query()
            .Include(p => p.PromotionPackage)
            .Include(p => p.Listing)
            .Where(p => p.PromotionStatus == "Active" && p.EndsAt <= utcNow)
            .ToListAsync(cancellationToken);

        if (expiredPromotions.Count == 0)
            return ServiceResult<int>.Success(0, _localizer["ListingPromotions.Loaded"]);

        var expiredPromotionIds = expiredPromotions.Select(promotion => promotion.Id).ToArray();
        var affectedListings = expiredPromotions
            .Where(promotion => promotion.Listing is not null)
            .Select(promotion => promotion.Listing!)
            .GroupBy(listing => listing.Id)
            .Select(group => group.First())
            .ToList();

        foreach (var promotion in expiredPromotions)
        {
            promotion.PromotionStatus = "Expired";
            promotion.IsActive = false;
            promotion.UpdatedAt = utcNow;

            // Revert listing flags — only if no other active promotion is present
            _unitOfWork.Repository<ListingPromotion>().Update(promotion);
        }

        foreach (var listing in affectedListings)
        {
            await RecalculateListingPromotionFlagsAsync(
                listing,
                utcNow,
                expiredPromotionIds,
                cancellationToken);

            _unitOfWork.Repository<AutoParts.Core.Entities.Listings.Listing>().Update(listing);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<int>.Success(
            expiredPromotions.Count,
            _localizer["ListingPromotions.Loaded"]);
    }

    public async Task<ServiceResult<ListingPromotionDto>> ApproveListingPromotionAsync(
        int promotionId,
        int adminUserId,
        CancellationToken cancellationToken = default)
    {
        if (promotionId <= 0 || adminUserId <= 0)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.NotFound"]);

        var promotion = await GetListingPromotionForMutationAsync(promotionId, cancellationToken);
        if (promotion is null)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.NotFound"]);

        if (promotion.PromotionStatus != "Pending")
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.NotFound"]);

        if (!IsPublicListing(promotion.Listing))
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.ListingNotFound"]);

        if (!CanApproveWithoutPayment(promotion))
            return ServiceResult<ListingPromotionDto>.Failure(PaidPromotionsUnavailableMessage);

        var now = DateTime.UtcNow;
        promotion.PromotionStatus = "Active";
        promotion.StartsAt = now;
        promotion.EndsAt = now.AddDays(Math.Max(1, promotion.PromotionPackage.DurationDays ?? 1));
        promotion.IsActive = true;
        promotion.ApprovedAt = now;
        promotion.ApprovedByAdminId = adminUserId;
        promotion.UpdatedAt = now;
        promotion.UpdatedByUserId = adminUserId;

        if (promotion.PromotionPackage.MakesVip)
            promotion.Listing.IsVip = true;

        if (promotion.PromotionPackage.MakesFeatured ||
            promotion.PromotionPackage.HighlightsListing ||
            promotion.PromotionPackage.MovesToTop)
        {
            promotion.Listing.IsFeatured = true;
        }

        _unitOfWork.Repository<ListingPromotion>().Update(promotion);
        _unitOfWork.Repository<AutoParts.Core.Entities.Listings.Listing>().Update(promotion.Listing);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<ListingPromotionDto>.Success(
            promotion.ToDto(),
            _localizer["ListingPromotions.Approved"]);
    }

    public async Task<ServiceResult<ListingPromotionDto>> RejectListingPromotionAsync(
        int promotionId,
        RejectListingPromotionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (promotionId <= 0 || request is null || request.AdminUserId <= 0)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.NotFound"]);

        if (string.IsNullOrWhiteSpace(request.Reason))
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["Common.ValidationFailed"]);

        var promotion = await GetListingPromotionForMutationAsync(promotionId, cancellationToken);
        if (promotion is null)
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.NotFound"]);

        if (promotion.PromotionStatus != "Pending")
            return ServiceResult<ListingPromotionDto>.Failure(_localizer["ListingPromotions.NotFound"]);

        var now = DateTime.UtcNow;
        promotion.PromotionStatus = "Rejected";
        promotion.IsActive = false;
        promotion.RejectionReason = request.Reason.Trim();
        promotion.UpdatedAt = now;
        promotion.UpdatedByUserId = request.AdminUserId;

        _unitOfWork.Repository<ListingPromotion>().Update(promotion);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<ListingPromotionDto>.Success(
            promotion.ToDto(),
            _localizer["ListingPromotions.Rejected"]);
    }

    public async Task<ServiceResult<SellerSubscriptionDto>> CreateSellerSubscriptionAsync(
        CreateSellerSubscriptionRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateSellerSubscriptionRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<SellerSubscriptionDto>.Failure(validationErrors);

        var seller = await _sellerRepository.GetQueryable()
            .FirstOrDefaultAsync(item => item.Id == request.SellerProfileId, cancellationToken);

        if (seller is null)
            return ServiceResult<SellerSubscriptionDto>.Failure(_localizer["SellerSubscriptions.SellerNotFound"]);

        if (seller.OwnerUserId.HasValue && seller.OwnerUserId.Value != request.UserId)
            return ServiceResult<SellerSubscriptionDto>.Failure(_localizer["SellerSubscriptions.SellerNotFound"]);

        var activeSubscription = await _promotionRepository.GetActiveSellerSubscriptionAsync(
            request.SellerProfileId,
            cancellationToken);

        if (activeSubscription is not null)
            return ServiceResult<SellerSubscriptionDto>.Failure(_localizer["SellerSubscriptions.AlreadyActive"]);

        var package = await GetActivePackageAsync(request.PromotionPackageId, cancellationToken);
        if (package is null)
            return ServiceResult<SellerSubscriptionDto>.Failure(_localizer["PromotionPackages.NotFound"]);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var now = DateTime.UtcNow;
            var subscription = new SellerSubscription
            {
                SellerProfileId = request.SellerProfileId,
                PromotionPackageId = request.PromotionPackageId,
                StartsAt = now,
                EndsAt = now.AddDays(package.DurationDays ?? 1),
                IsActive = package.Price <= 0,
                Status = package.Price <= 0 ? "Active" : "PendingPayment",
                PackageCodeSnapshot = package.Code,
                PackageNameSnapshot = package.Name,
                PackageTypeSnapshot = package.PackageType,
                DurationDaysSnapshot = package.DurationDays,
                StoreBadgeEnabled = package.EnablesPremium,
                StoreFeaturedEnabled = package.MakesFeatured,
                StorePriorityBoostEnabled = package.EnablesPremium,
                MonthlyManualBumpCreditsSnapshot = package.ManualBumpCreditAmount,
                DisplayPrioritySnapshot = package.DisplayPriority
            };

            if (package.Price > 0)
            {
                var payment = await CreatePaymentTransactionEntityAsync(
                    request.UserId,
                    request.PaymentProviderId,
                    package.Price,
                    package.CurrencyId,
                    "seller_subscription",
                    cancellationToken);

                await _unitOfWork.Repository<PaymentTransaction>().AddAsync(payment, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                subscription.PaymentTransactionId = payment.Id;
            }

            await _unitOfWork.Repository<SellerSubscription>().AddAsync(subscription, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            subscription.PromotionPackage = package;

            return ServiceResult<SellerSubscriptionDto>.Success(
                subscription.ToDto(),
                _localizer["SellerSubscriptions.Created"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<SellerSubscriptionDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<List<AdPlacementDto>>> GetAdPlacementsAsync(
        CancellationToken cancellationToken = default)
    {
        var placements = await _unitOfWork.Repository<AdPlacement>()
            .Query()
            .AsNoTracking()
            .Where(placement => placement.IsActive)
            .OrderBy(placement => placement.DisplayOrder)
            .ThenBy(placement => placement.Name)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<AdPlacementDto>>.Success(
            placements.Select(placement => placement.ToDto()).ToList(),
            _localizer["AdPlacements.Loaded"]);
    }

    public async Task<ServiceResult<AdCampaignDto>> CreateAdCampaignAsync(
        CreateAdCampaignRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateAdCampaignRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<AdCampaignDto>.Failure(validationErrors);

        var placement = await _unitOfWork.Repository<AdPlacement>()
            .Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                item => item.Id == request.AdPlacementId && item.IsActive,
                cancellationToken);

        if (placement is null)
            return ServiceResult<AdCampaignDto>.Failure(_localizer["AdCampaigns.NotFound"]);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var campaign = new AdCampaign
            {
                AdPlacementId = request.AdPlacementId,
                Title = request.Title.Trim(),
                ImageUrl = request.ImageUrl?.Trim(),
                TargetUrl = request.TargetUrl?.Trim(),
                StartsAt = request.StartsAt,
                EndsAt = request.EndsAt,
                IsActive = !request.Amount.HasValue || request.Amount.Value <= 0
            };

            if (request.Amount.HasValue && request.Amount.Value > 0)
            {
                var currencyId = await GetCurrencyIdAsync("AZN", cancellationToken);
                if (!currencyId.HasValue)
                    throw new InvalidOperationException("Currency was not found.");

                var payment = await CreatePaymentTransactionEntityAsync(
                    request.UserId,
                    request.PaymentProviderId,
                    request.Amount.Value,
                    currencyId.Value,
                    "ad_campaign",
                    cancellationToken);

                await _unitOfWork.Repository<PaymentTransaction>().AddAsync(payment, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                campaign.PaymentTransactionId = payment.Id;
            }

            await _unitOfWork.Repository<AdCampaign>().AddAsync(campaign, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            campaign.AdPlacement = placement;

            return ServiceResult<AdCampaignDto>.Success(
                campaign.ToDto(),
                _localizer["AdCampaigns.Created"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<AdCampaignDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<List<PaymentProviderDto>>> GetPaymentProvidersAsync(
        CancellationToken cancellationToken = default)
    {
        var providers = await _paymentRepository.GetActiveProvidersAsync(cancellationToken);

        return ServiceResult<List<PaymentProviderDto>>.Success(
            providers.Select(provider => provider.ToDto()).ToList(),
            _localizer["PaymentProviders.Loaded"]);
    }

    public async Task<ServiceResult<PaymentTransactionMutationResultDto>> CreatePaymentTransactionAsync(
        CreatePaymentTransactionRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidatePaymentTransactionRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<PaymentTransactionMutationResultDto>.Failure(validationErrors);

        var currencyId = await GetCurrencyIdAsync(request.CurrencyCode, cancellationToken);
        if (!currencyId.HasValue)
            return ServiceResult<PaymentTransactionMutationResultDto>.Failure(_localizer["PaymentTransactions.InvalidAmount"]);

        try
        {
            var payment = await CreatePaymentTransactionEntityAsync(
                request.UserId,
                request.PaymentProviderId,
                request.Amount,
                currencyId.Value,
                request.PurposeType,
                cancellationToken);

            ApplyRelatedEntity(payment, request.PurposeType, request.RelatedEntityId);

            await _unitOfWork.Repository<PaymentTransaction>().AddAsync(payment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<PaymentTransactionMutationResultDto>.Success(
                payment.ToMutationResultDto(),
                _localizer["PaymentTransactions.Created"]);
        }
        catch
        {
            return ServiceResult<PaymentTransactionMutationResultDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<PaymentTransactionDto>> GetPaymentTransactionAsync(
        string transactionNumber,
        int? userId = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(transactionNumber))
            return ServiceResult<PaymentTransactionDto>.Failure(_localizer["PaymentTransactions.NotFound"]);

        var transaction = await _paymentRepository.GetTransactionByNumberAsync(
            transactionNumber.Trim(),
            cancellationToken);

        if (transaction is null)
            return ServiceResult<PaymentTransactionDto>.Failure(_localizer["PaymentTransactions.NotFound"]);

        if (userId.HasValue && transaction.UserId != userId.Value)
            return ServiceResult<PaymentTransactionDto>.Failure(_localizer["PaymentTransactions.NotFound"]);

        var dto = transaction.ToDto();
        dto.CurrencyCode = await GetCurrencyCodeAsync(transaction.CurrencyId, cancellationToken);

        return ServiceResult<PaymentTransactionDto>.Success(
            dto,
            _localizer["PaymentTransactions.Loaded"]);
    }

    public async Task<ServiceResult<List<PaymentTransactionDto>>> GetLatestPaymentTransactionsAsync(
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        take = NormalizeTake(take);

        var transactions = await _unitOfWork.Repository<PaymentTransaction>()
            .Query()
            .AsNoTracking()
            .Include(item => item.PaymentProvider)
            .Where(item => !item.IsDeleted)
            .OrderByDescending(item => item.CreatedAt)
            .ThenByDescending(item => item.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

        var currencyIds = transactions
            .Select(item => item.CurrencyId)
            .Distinct()
            .ToArray();

        var currencyCodes = await _unitOfWork.Repository<Currency>()
            .Query()
            .AsNoTracking()
            .Where(currency => currencyIds.Contains(currency.Id))
            .ToDictionaryAsync(
                currency => currency.Id,
                currency => currency.Code,
                cancellationToken);

        var dtos = transactions.Select(transaction =>
        {
            var dto = transaction.ToDto();
            dto.CurrencyCode = currencyCodes.GetValueOrDefault(transaction.CurrencyId);
            return dto;
        }).ToList();

        return ServiceResult<List<PaymentTransactionDto>>.Success(
            dtos,
            _localizer["PaymentTransactions.AdminLoaded"]);
    }

    public async Task<ServiceResult<PaymentTransactionDto>> ChangePaymentStatusAsync(
        string transactionNumber,
        ChangePaymentStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(transactionNumber))
            return ServiceResult<PaymentTransactionDto>.Failure(_localizer["PaymentTransactions.NotFound"]);

        if (request is null ||
            string.IsNullOrWhiteSpace(request.NewStatusCode) ||
            !AllowedPaymentStatuses.Contains(request.NewStatusCode.Trim()))
        {
            return ServiceResult<PaymentTransactionDto>.Failure(_localizer["PaymentTransactions.InvalidStatus"]);
        }

        var transaction = await _unitOfWork.Repository<PaymentTransaction>()
            .Query()
            .Include(item => item.PaymentProvider)
            .FirstOrDefaultAsync(
                item => item.TransactionNumber == transactionNumber.Trim(),
                cancellationToken);

        if (transaction is null)
            return ServiceResult<PaymentTransactionDto>.Failure(_localizer["PaymentTransactions.NotFound"]);

        transaction.StatusCode = request.NewStatusCode.Trim().ToLowerInvariant();
        transaction.ProviderReference = request.ProviderReference?.Trim() ?? transaction.ProviderReference;

        if (transaction.StatusCode == "paid")
            transaction.PaidAt ??= DateTime.UtcNow;

        if (transaction.StatusCode == "failed")
        {
            transaction.FailedAt ??= DateTime.UtcNow;
            transaction.FailureReason = request.Note?.Trim();
        }

        _unitOfWork.Repository<PaymentTransaction>().Update(transaction);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = transaction.ToDto();
        dto.CurrencyCode = await GetCurrencyCodeAsync(transaction.CurrencyId, cancellationToken);

        return ServiceResult<PaymentTransactionDto>.Success(
            dto,
            _localizer["PaymentTransactions.StatusChanged"]);
    }

    private async Task<PromotionPackage?> GetActivePackageAsync(
        int packageId,
        CancellationToken cancellationToken)
    {
        return await _unitOfWork.Repository<PromotionPackage>()
            .Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                package => package.Id == packageId && package.IsActive,
                cancellationToken);
    }

    private async Task<ListingPromotion?> GetListingPromotionForMutationAsync(
        int promotionId,
        CancellationToken cancellationToken)
    {
        return await _unitOfWork.Repository<ListingPromotion>()
            .Query()
            .Include(promotion => promotion.PromotionPackage)
            .Include(promotion => promotion.Listing)
                .ThenInclude(listing => listing.Currency)
            .FirstOrDefaultAsync(
                promotion => promotion.Id == promotionId,
                cancellationToken);
    }

    private async Task<Dictionary<int, PaymentTransaction>> GetPaymentsByPromotionIdsAsync(
        IReadOnlyList<ListingPromotion> promotions,
        CancellationToken cancellationToken)
    {
        var paymentIds = promotions
            .Select(promotion => promotion.PaymentTransactionId)
            .Where(paymentId => paymentId.HasValue)
            .Select(paymentId => paymentId!.Value)
            .Distinct()
            .ToArray();

        if (paymentIds.Length == 0)
            return new Dictionary<int, PaymentTransaction>();

        return await _unitOfWork.Repository<PaymentTransaction>()
            .Query()
            .AsNoTracking()
            .Include(payment => payment.PaymentProvider)
            .Where(payment => paymentIds.Contains(payment.Id))
            .ToDictionaryAsync(payment => payment.Id, cancellationToken);
    }

    private ListingPromotionDto ToListingPromotionDto(
        ListingPromotion promotion,
        PaymentTransaction? payment)
    {
        var dto = promotion.ToDto();
        dto.StatusCode = MonetizationMappingExtensions.ResolvePromotionStatus(
            promotion,
            payment?.StatusCode);
        dto.RejectionReason = payment?.FailureReason;
        dto.CurrencyCode = promotion.Listing?.Currency?.Code;
        dto.PaymentTransactionNumber = payment?.TransactionNumber;
        return dto;
    }

    private static bool IsPublicListing(AutoParts.Core.Entities.Listings.Listing listing)
    {
        return listing.Status == ListingStatus.Approved &&
            (!listing.ExpiresAt.HasValue || listing.ExpiresAt > DateTime.UtcNow);
    }

    private static bool CanRequestWithoutPayment(PromotionPackage package)
    {
        return package.IsFreeCurrently && package.Price <= 0m;
    }

    private static bool CanApproveWithoutPayment(ListingPromotion promotion)
    {
        return promotion.IsFree &&
            promotion.PaymentTransactionId is null &&
            promotion.PromotionPackage.IsFreeCurrently &&
            promotion.PromotionPackage.Price <= 0m;
    }

    private async Task<PaymentTransaction> CreatePaymentTransactionEntityAsync(
        int? userId,
        int? paymentProviderId,
        decimal amount,
        int currencyId,
        string purposeType,
        CancellationToken cancellationToken)
    {
        var providerId = await ResolvePaymentProviderIdAsync(paymentProviderId, cancellationToken);
        if (!providerId.HasValue)
            throw new InvalidOperationException("Payment provider was not found.");

        return new PaymentTransaction
        {
            PaymentProviderId = providerId.Value,
            TransactionNumber = await GenerateTransactionNumberAsync(cancellationToken),
            PurposeType = purposeType.Trim(),
            Amount = amount,
            CurrencyId = currencyId,
            StatusCode = "pending",
            UserId = userId
        };
    }

    private async Task<int?> ResolvePaymentProviderIdAsync(
        int? paymentProviderId,
        CancellationToken cancellationToken)
    {
        if (paymentProviderId.HasValue)
        {
            var exists = await _unitOfWork.Repository<PaymentProvider>()
                .Query()
                .AsNoTracking()
                .AnyAsync(
                    provider => provider.Id == paymentProviderId.Value && provider.IsActive,
                    cancellationToken);

            return exists ? paymentProviderId.Value : null;
        }

        var manualProvider = await _paymentRepository.GetProviderByCodeAsync("manual", cancellationToken);
        return manualProvider?.IsActive == true ? manualProvider.Id : null;
    }

    private async Task<string> GenerateTransactionNumberAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            var number = $"PAY-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 10000)}";

            if (!await _paymentRepository.TransactionNumberExistsAsync(number, cancellationToken))
                return number;
        }
    }

    private async Task<int?> GetCurrencyIdAsync(
        string? code,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
            return null;

        return await _unitOfWork.Repository<Currency>()
            .Query()
            .AsNoTracking()
            .Where(currency => currency.Code == code.Trim().ToUpperInvariant())
            .Select(currency => (int?)currency.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<string?> GetCurrencyCodeAsync(
        int currencyId,
        CancellationToken cancellationToken)
    {
        return await _unitOfWork.Repository<Currency>()
            .Query()
            .AsNoTracking()
            .Where(currency => currency.Id == currencyId)
            .Select(currency => currency.Code)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private static void ApplyRelatedEntity(
        PaymentTransaction payment,
        string purposeType,
        int? relatedEntityId)
    {
        if (!relatedEntityId.HasValue)
            return;

        switch (purposeType.Trim().ToLowerInvariant())
        {
            case "listing_promotion":
                payment.ListingPromotionId = relatedEntityId;
                break;
            case "seller_subscription":
                payment.SellerSubscriptionId = relatedEntityId;
                break;
            case "ad_campaign":
                payment.AdCampaignId = relatedEntityId;
                break;
        }
    }

    private List<string> ValidateListingPromotionRequest(CreateListingPromotionRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (request.UserId <= 0 || request.ListingId <= 0)
            errors.Add(_localizer["ListingPromotions.ListingNotFound"]);

        if (request.PromotionPackageId <= 0)
            errors.Add(_localizer["PromotionPackages.NotFound"]);

        return errors;
    }

    private List<string> ValidateSellerSubscriptionRequest(CreateSellerSubscriptionRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (request.UserId <= 0 || request.SellerProfileId <= 0)
            errors.Add(_localizer["SellerSubscriptions.SellerNotFound"]);

        if (request.PromotionPackageId <= 0)
            errors.Add(_localizer["PromotionPackages.NotFound"]);

        return errors;
    }

    private List<string> ValidateAdCampaignRequest(CreateAdCampaignRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (request.UserId <= 0 || request.AdPlacementId <= 0)
            errors.Add(_localizer["AdCampaigns.NotFound"]);

        if (string.IsNullOrWhiteSpace(request.Title))
            errors.Add(_localizer["Common.ValidationFailed"]);

        if (request.StartsAt >= request.EndsAt)
            errors.Add(_localizer["Common.ValidationFailed"]);

        if (request.Amount.HasValue && request.Amount.Value < 0)
            errors.Add(_localizer["PaymentTransactions.InvalidAmount"]);

        return errors;
    }

    private List<string> ValidatePaymentTransactionRequest(CreatePaymentTransactionRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (request.Amount <= 0)
            errors.Add(_localizer["PaymentTransactions.InvalidAmount"]);

        if (string.IsNullOrWhiteSpace(request.PurposeType))
            errors.Add(_localizer["Common.ValidationFailed"]);

        return errors;
    }

    private async Task RecalculateListingPromotionFlagsAsync(
        AutoParts.Core.Entities.Listings.Listing listing,
        DateTime utcNow,
        IReadOnlyCollection<int> excludedPromotionIds,
        CancellationToken cancellationToken)
    {
        var activePromotions = await _unitOfWork.Repository<ListingPromotion>()
            .Query()
            .AsNoTracking()
            .Include(promotion => promotion.PromotionPackage)
            .Where(promotion =>
                promotion.ListingId == listing.Id &&
                !excludedPromotionIds.Contains(promotion.Id) &&
                promotion.PromotionStatus == "Active" &&
                promotion.IsActive &&
                promotion.StartsAt <= utcNow &&
                promotion.EndsAt > utcNow)
            .ToListAsync(cancellationToken);

        listing.IsVip = activePromotions.Any(promotion =>
            promotion.PromotionPackage.MakesVip);

        listing.IsFeatured = activePromotions.Any(promotion =>
            promotion.PromotionPackage.MakesFeatured ||
            promotion.PromotionPackage.HighlightsListing ||
            promotion.PromotionPackage.MovesToTop);
    }

    private static string NormalizePromotionStatus(string status)
    {
        var normalized = status.Trim().ToLowerInvariant();

        return normalized switch
        {
            "pending" or "pendingapproval" or "pending_approval" or "pending-payment" or "pending_payment" => "Pending",
            "active" => "Active",
            "rejected" or "failed" => "Rejected",
            "expired" => "Expired",
            "cancelled" or "canceled" => "Cancelled",
            _ => status.Trim()
        };
    }

    private static int NormalizeTake(int take)
    {
        if (take < 1)
            return 50;

        return take > 100 ? 100 : take;
    }
}

