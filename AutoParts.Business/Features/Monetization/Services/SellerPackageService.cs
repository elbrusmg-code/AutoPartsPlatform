using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Monetization.Dtos;
using AutoParts.Business.Features.Monetization.Interfaces;
using AutoParts.Core.Entities.Admin;
using AutoParts.Core.Entities.Promotions;
using AutoParts.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Monetization.Services;

public sealed class SellerPackageService : ISellerPackageService
{
    private const string CreditType = "ManualListingBump";
    private readonly AutoPartsDbContext _db;
    public SellerPackageService(AutoPartsDbContext db) => _db = db;

    public async Task<ServiceResult<SellerPackageSubscriptionDto>> ActivateAsync(ActivateSellerPackageRequest r, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(r.Reason)) return ServiceResult<SellerPackageSubscriptionDto>.Failure("Səbəb tələb olunur.");
        if (r.DiscountPercent is < 0 or > 100) return ServiceResult<SellerPackageSubscriptionDto>.Failure("Endirim faizi 0-100 aralığında olmalıdır.");
        if (r.MonthlyManualBumpCredits < 0) return ServiceResult<SellerPackageSubscriptionDto>.Failure("Kredit sayı mənfi ola bilməz.");
        var seller = await _db.SellerProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.SellerProfileId && !x.IsDeleted, ct);
        if (seller is null) return ServiceResult<SellerPackageSubscriptionDto>.Failure("Satıcı profili tapılmadı.");
        var package = await _db.PromotionPackages.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.PackageId && !x.IsDeleted && x.IsActive, ct);
        if (package is null) return ServiceResult<SellerPackageSubscriptionDto>.Failure("Paket tapılmadı.");
        var target = package.TargetType.Trim().ToLowerInvariant();
        var type = package.PackageType.Trim();
        if (target is not ("seller" or "seller_profile" or "store") && type is not ("StorePremium" or "SellerPlan"))
            return ServiceResult<SellerPackageSubscriptionDto>.Failure("Paket Seller/Store hədəfi üçün uyğun deyil.");
        var now = DateTime.UtcNow;
        await _db.SellerSubscriptions.Where(x => x.Status == "Active" && x.EndsAt <= now).ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, "Expired").SetProperty(x => x.IsActive, false), ct);
        if (await _db.SellerSubscriptions.AnyAsync(x => x.SellerProfileId == r.SellerProfileId && x.PackageTypeSnapshot == type && x.Status == "Active" && x.EndsAt > now, ct))
            return ServiceResult<SellerPackageSubscriptionDto>.Failure("Bu tip üçün artıq aktiv satıcı paketi mövcuddur.");
        var duration = r.DurationDays ?? package.DurationDays ?? 30;
        if (duration <= 0) return ServiceResult<SellerPackageSubscriptionDto>.Failure("Müddət 0-dan böyük olmalıdır.");
        var credits = r.MonthlyManualBumpCredits ?? package.ManualBumpCreditAmount;
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        var sub = new SellerSubscription
        {
            SellerProfileId=seller.Id, PromotionPackageId=package.Id, Status="Active", IsActive=true, StartsAt=now, EndsAt=now.AddDays(duration),
            PackageCodeSnapshot=package.Code, PackageNameSnapshot=package.Name, PackageTypeSnapshot=type, DurationDaysSnapshot=duration,
            StoreBadgeEnabled=r.StoreBadgeEnabled ?? package.EnablesPremium, StoreFeaturedEnabled=r.StoreFeaturedEnabled ?? package.MakesFeatured,
            StorePriorityBoostEnabled=r.StorePriorityBoostEnabled ?? package.EnablesPremium, MonthlyManualBumpCreditsSnapshot=credits,
            ListingPromotionDiscountPercentSnapshot=r.DiscountPercent, DisplayPrioritySnapshot=package.DisplayPriority,
            NextCreditGrantAt=credits is > 0 ? now.AddMonths(1) : null, AdminNote=r.Reason
        };
        _db.SellerSubscriptions.Add(sub); await _db.SaveChangesAsync(ct);
        if (credits is > 0)
        {
            var account = await _db.PromotionCreditAccounts.FromSqlInterpolated($"SELECT *, xmin FROM \"PromotionCreditAccounts\" WHERE \"SellerProfileId\" = {seller.Id} AND \"CreditType\" = {CreditType} FOR UPDATE").SingleOrDefaultAsync(ct);
            if (account is null) { account = new PromotionCreditAccount { SellerProfileId=seller.Id, CreditType=CreditType }; _db.PromotionCreditAccounts.Add(account); await _db.SaveChangesAsync(ct); }
            var key=$"seller-subscription:{sub.Id}:initial-credit";
            if (!await _db.PromotionCreditLedgerEntries.AnyAsync(x => x.IdempotencyKey == key, ct))
            {
                account.Balance += credits.Value;
                _db.PromotionCreditLedgerEntries.Add(new PromotionCreditLedgerEntry { PromotionCreditAccountId=account.Id, EntryType="Grant", QuantitySigned=credits.Value, BalanceAfter=account.Balance, IdempotencyKey=key, AdminUserId=r.AdminUserId, Reason=$"Seller subscription #{sub.Id}: {sub.PackageNameSnapshot}" });
                sub.GrantedManualBumpCreditsTotal=credits.Value; sub.LastCreditGrantAt=now;
            }
        }
        _db.AdminActionLogs.Add(new AdminActionLog { AdminUserId=r.AdminUserId, ActionCode="seller_subscription_activated", TargetEntityName=nameof(SellerSubscription), TargetEntityId=sub.Id, Reason=r.Reason, Description=$"Seller #{seller.Id}; {sub.PackageNameSnapshot}" });
        await _db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        return ServiceResult<SellerPackageSubscriptionDto>.Success(await Query().SingleAsync(x => x.Id == sub.Id, ct));
    }

    public async Task<ServiceResult<List<SellerPackageSubscriptionDto>>> GetAdminAsync(CancellationToken ct=default) => ServiceResult<List<SellerPackageSubscriptionDto>>.Success(await Query().OrderByDescending(x=>x.Id).Take(200).ToListAsync(ct));
    public async Task<ServiceResult<SellerPackageSubscriptionDto>> GetAsync(int id,CancellationToken ct=default) { var x=await Query().FirstOrDefaultAsync(x=>x.Id==id,ct); return x is null?ServiceResult<SellerPackageSubscriptionDto>.Failure("Abunəlik tapılmadı."):ServiceResult<SellerPackageSubscriptionDto>.Success(x); }
    public async Task<ServiceResult<List<SellerPackageSubscriptionDto>>> GetMineAsync(int userId,CancellationToken ct=default) => ServiceResult<List<SellerPackageSubscriptionDto>>.Success(await Query().Where(x=>_db.SellerProfiles.Any(s=>s.Id==x.SellerProfileId&&s.OwnerUserId==userId)).OrderByDescending(x=>x.Id).ToListAsync(ct));

    public async Task<ServiceResult<SellerPackageSubscriptionDto>> ChangeStatusAsync(int id,string operation,SellerPackageActionRequest r,CancellationToken ct=default)
    {
        if(string.IsNullOrWhiteSpace(r.Reason))return ServiceResult<SellerPackageSubscriptionDto>.Failure("Səbəb tələb olunur.");
        var x=await _db.SellerSubscriptions.FirstOrDefaultAsync(x=>x.Id==id,ct);if(x is null)return ServiceResult<SellerPackageSubscriptionDto>.Failure("Abunəlik tapılmadı.");var now=DateTime.UtcNow;
        switch(operation){case "cancel":x.Status="Cancelled";x.IsActive=false;x.CancelledAt=now;x.CancelReason=r.Reason;break;case "suspend" when x.Status=="Active":x.Status="Suspended";x.IsActive=false;x.AdminNote=r.Reason;break;case "resume" when x.Status=="Suspended":if(x.EndsAt<=now)return ServiceResult<SellerPackageSubscriptionDto>.Failure("Müddəti bitmiş abunəlik davam etdirilə bilməz.");if(await _db.SellerSubscriptions.AnyAsync(s=>s.Id!=id&&s.SellerProfileId==x.SellerProfileId&&s.PackageTypeSnapshot==x.PackageTypeSnapshot&&s.Status=="Active",ct))return ServiceResult<SellerPackageSubscriptionDto>.Failure("Eyni tipdə aktiv paket artıq mövcuddur.");x.Status="Active";x.IsActive=true;break;default:return ServiceResult<SellerPackageSubscriptionDto>.Failure("Status əməliyyatı mümkün deyil.");}
        _db.AdminActionLogs.Add(new AdminActionLog{AdminUserId=r.AdminUserId,ActionCode=$"seller_subscription_{operation}",TargetEntityName=nameof(SellerSubscription),TargetEntityId=id,Reason=r.Reason});await _db.SaveChangesAsync(ct);return ServiceResult<SellerPackageSubscriptionDto>.Success(await Query().SingleAsync(y=>y.Id==id,ct));
    }

    private IQueryable<SellerPackageSubscriptionDto> Query()=>_db.SellerSubscriptions.AsNoTracking().Select(x=>new SellerPackageSubscriptionDto{Id=x.Id,SellerProfileId=x.SellerProfileId,SellerName=x.SellerProfile.Name,SellerSlug=x.SellerProfile.Slug,PromotionPackageId=x.PromotionPackageId,Status=x.Status,PackageCode=x.PackageCodeSnapshot,PackageName=x.PackageNameSnapshot,PackageType=x.PackageTypeSnapshot,StartsAt=x.StartsAt,EndsAt=x.EndsAt,StoreBadgeEnabled=x.StoreBadgeEnabled,StoreFeaturedEnabled=x.StoreFeaturedEnabled,StorePriorityBoostEnabled=x.StorePriorityBoostEnabled,MonthlyManualBumpCredits=x.MonthlyManualBumpCreditsSnapshot,DiscountPercent=x.ListingPromotionDiscountPercentSnapshot,DisplayPriority=x.DisplayPrioritySnapshot,GrantedManualBumpCreditsTotal=x.GrantedManualBumpCreditsTotal,LastCreditGrantAt=x.LastCreditGrantAt,NextCreditGrantAt=x.NextCreditGrantAt,CancelReason=x.CancelReason});
}
