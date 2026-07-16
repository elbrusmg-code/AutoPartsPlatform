using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Monetization.Dtos;
using AutoParts.Business.Features.Monetization.Interfaces;
using AutoParts.Core.Entities.Promotions;
using AutoParts.Core.Enums;
using AutoParts.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Monetization.Services;

public sealed class PromotionShopService : IPromotionShopService
{
    private const string PaymentDisabled = "Ödəniş sistemi hələ aktiv deyil. Bu paket hazırda alına bilməz.";
    private const string CreditType = "ManualListingBump";
    private readonly AutoPartsDbContext _db;
    public PromotionShopService(AutoPartsDbContext db) => _db = db;

    public async Task<ServiceResult<PromotionShopDto>> GetShopAsync(int userId, CancellationToken ct = default)
    {
        var seller = await _db.SellerProfiles.AsNoTracking().Include(x => x.SellerProfileType).FirstOrDefaultAsync(x => x.OwnerUserId == userId && !x.IsDeleted, ct);
        var entities=await _db.PromotionPackages.AsNoTracking().Include(x=>x.Plans.Where(p=>p.IsActive&&!p.IsDeleted)).Where(x=>x.IsActive&&!x.IsDeleted)
            .OrderBy(x=>x.DisplayOrder).ToListAsync(ct);
        if(seller is not null)entities=entities.Where(x=>string.IsNullOrWhiteSpace(x.AllowedSellerType)||string.Equals(x.AllowedSellerType,seller.SellerProfileType.Name,StringComparison.OrdinalIgnoreCase)).ToList();
        var currencies=await _db.Currencies.AsNoTracking().ToDictionaryAsync(x=>x.Id,x=>x.Code,ct);
        return ServiceResult<PromotionShopDto>.Success(new PromotionShopDto{Packages=entities.Select(x=>MapPackage(x,currencies)).ToList()});
    }

    public async Task<ServiceResult<PromotionShopPackageDto>> GetPackageAsync(int userId,string packageCode,CancellationToken ct=default)
    {
        var shop=await GetShopAsync(userId,ct);if(!shop.Succeeded||shop.Data is null)return ServiceResult<PromotionShopPackageDto>.Failure(shop.Errors);
        var package=shop.Data.Packages.FirstOrDefault(x=>string.Equals(x.Code,packageCode,StringComparison.OrdinalIgnoreCase));
        return package is null?ServiceResult<PromotionShopPackageDto>.Failure("Paket tapılmadı."):ServiceResult<PromotionShopPackageDto>.Success(package);
    }

    public async Task<ServiceResult<PromotionEntitlementsDto>> GetEntitlementsAsync(int userId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var sellerIds = _db.SellerProfiles.Where(s => s.OwnerUserId == userId && !s.IsDeleted).Select(s => s.Id);
        var account = await _db.PromotionCreditAccounts.AsNoTracking().FirstOrDefaultAsync(x => x.CreditType == CreditType &&
            ((x.OwnerUserId == userId && x.SellerProfileId == null) || (x.SellerProfileId.HasValue && sellerIds.Contains(x.SellerProfileId.Value))), ct);
        var lastUsedAt = account is null ? null : await _db.PromotionCreditLedgerEntries.AsNoTracking()
            .Where(x => x.PromotionCreditAccountId == account.Id && x.EntryType == "Consume")
            .OrderByDescending(x => x.CreatedAt).Select(x => (DateTime?)x.CreatedAt).FirstOrDefaultAsync(ct);
        var usedCount=account is null?0:await _db.PromotionCreditLedgerEntries.AsNoTracking().Where(x=>x.PromotionCreditAccountId==account.Id&&x.EntryType=="Consume").SumAsync(x=>-x.QuantitySigned,ct);
        var result = new PromotionEntitlementsDto { ManualBump = new ManualBumpEntitlementDto { Balance=account?.Balance??0,UsedCount=usedCount,LastUsedAt=lastUsedAt } };

        var autoRows = await _db.ListingAutoBumpSubscriptions.AsNoTracking()
            .Where(x => (x.OwnerUserId==userId || (x.SellerProfileId.HasValue&&sellerIds.Contains(x.SellerProfileId.Value))) && x.Status == "Active" && x.EndsAt > now)
            .OrderByDescending(x=>x.CreatedAt)
            .Select(x => new {x.Id,x.Status,x.IntervalMinutes,x.MaxBumpCount,x.CompletedBumpCount,x.NextRunAt,x.EndsAt,x.ListingId,x.Listing.Title,x.Listing.Slug,PackageName=x.PromotionPurchase!=null?x.PromotionPurchase.PackageNameSnapshot:(x.PromotionPackage!=null?x.PromotionPackage.Name:"Avtomatik yuxarı çəkmə"),PlanName=x.PromotionPurchase!=null?x.PromotionPurchase.PlanLabelSnapshot:null}).ToListAsync(ct);
        result.AutoBumpSubscriptions = autoRows.Select(x=>new SellerAutoBumpEntitlementDto {Id=x.Id,PackageName=x.PackageName,PlanName=x.PlanName??"Auto Bump",Status=x.Status,StatusLabel=StatusLabel(x.Status),IntervalMinutes=x.IntervalMinutes,MaxBumpCount=x.MaxBumpCount,CompletedBumpCount=x.CompletedBumpCount,ActiveListingCount=1,ListingCapacity=1,CapacityRemaining=0,NextRunAt=x.NextRunAt,EndsAt=x.EndsAt,Listings=[new PromotionListingOptionDto{Id=x.ListingId,Title=x.Title,Slug=x.Slug}]}).ToList();

        var promotionRows = await _db.ListingPromotions.AsNoTracking().IgnoreQueryFilters()
            .Where(x => x.RequestedByUserId == userId && !x.IsDeleted)
            .OrderByDescending(x=>x.CreatedAt).Take(50)
            .Select(x=>new {x.Id,x.ListingId,ListingTitle=x.Listing.Title,ListingSlug=x.Listing.Slug,PackageName=x.PromotionPackage.Name,Type=x.PromotionPackage.PackageType,Status=x.PromotionStatus,x.StartsAt,x.EndsAt,x.RejectionReason,PlanName=_db.PromotionPurchases.Where(p=>p.PurchaserUserId==userId&&p.TargetListingId==x.ListingId&&p.PromotionPackageId==x.PromotionPackageId).OrderByDescending(p=>p.Id).Select(p=>p.PlanLabelSnapshot).FirstOrDefault()}).ToListAsync(ct);
        result.ListingPromotions = promotionRows.Select(x=>new SellerListingPromotionEntitlementDto {Id=x.Id,ListingTitle=x.ListingTitle,ListingSlug=x.ListingSlug,PackageName=x.PackageName,PlanName=x.PlanName??"—",Type=x.Type,Status=EffectiveStatus(x.Status,x.EndsAt,now),StatusLabel=StatusLabel(EffectiveStatus(x.Status,x.EndsAt,now)),StartsAt=x.StartsAt,EndsAt=x.EndsAt,RejectionReason=x.RejectionReason}).ToList();

        var store = await _db.SellerSubscriptions.AsNoTracking().Where(x => sellerIds.Contains(x.SellerProfileId)).OrderByDescending(x=>x.EndsAt)
            .Select(x=>new {x.Status,x.EndsAt,x.PackageNameSnapshot,x.StoreBadgeEnabled,x.StorePriorityBoostEnabled,x.MonthlyManualBumpCreditsSnapshot,PlanName=x.PromotionPurchase!=null?x.PromotionPurchase.PlanLabelSnapshot:null}).FirstOrDefaultAsync(ct);
        if(store is not null){var status=EffectiveStatus(store.Status,store.EndsAt,now);var benefits=new List<string>();if(store.StoreBadgeEnabled)benefits.Add("Premium mağaza badge");if(store.StorePriorityBoostEnabled)benefits.Add("Mağaza prioriteti");if(store.MonthlyManualBumpCreditsSnapshot is >0)benefits.Add($"{store.MonthlyManualBumpCreditsSnapshot} manual bump krediti");result.StoreSubscription=new SellerStoreEntitlementDto{PackageName=store.PackageNameSnapshot,PlanName=store.PlanName??"—",Status=status,StatusLabel=StatusLabel(status),EndsAt=store.EndsAt,Benefits=benefits};}
        return ServiceResult<PromotionEntitlementsDto>.Success(result);
    }

    public async Task<ServiceResult<List<PromotionListingOptionDto>>> GetListingOptionsAsync(int userId,CancellationToken ct=default)
    {
        var now=DateTime.UtcNow;
        var items=await _db.Listings.AsNoTracking().Where(x=>x.OwnerUserId==userId&&!x.IsDeleted&&x.Status==ListingStatus.Approved&&x.ExpiresAt>now).OrderByDescending(x=>x.LastBumpedAt??x.CreatedAt).Select(x=>new PromotionListingOptionDto{Id=x.Id,Title=x.Title,Slug=x.Slug}).ToListAsync(ct);
        return ServiceResult<List<PromotionListingOptionDto>>.Success(items);
    }

    public async Task<ServiceResult<PromotionEntitlementsDto>> RemoveAutoBumpListingAsync(int userId,int subscriptionId,int listingId,CancellationToken ct=default)
    {
        var item=await _db.ListingAutoBumpSubscriptions.Include(x=>x.SellerProfile).FirstOrDefaultAsync(x=>x.Id==subscriptionId&&x.ListingId==listingId&&(x.OwnerUserId==userId||(x.SellerProfile!=null&&x.SellerProfile.OwnerUserId==userId)),ct);
        if(item is null)return ServiceResult<PromotionEntitlementsDto>.Failure("Avtomatik yuxarı çəkmə qeydi tapılmadı və ya sizə aid deyil.");
        if(item.Status!="Cancelled"){item.Status="Cancelled";item.CancelledAt=DateTime.UtcNow;item.CancelReason="Seller removed listing";item.LeaseToken=null;item.LeaseUntil=null;await _db.SaveChangesAsync(ct);}
        return await GetEntitlementsAsync(userId,ct);
    }

    public async Task<ServiceResult<PromotionShopActivationDto>> ActivateAsync(int userId, ActivatePromotionShopRequest r, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(r.IdempotencyKey) || r.IdempotencyKey.Length > 150)
            return ServiceResult<PromotionShopActivationDto>.Failure("Etibarlı idempotencyKey tələb olunur.");
        var existing = await _db.PromotionPurchases.AsNoTracking().FirstOrDefaultAsync(x => x.IdempotencyKey == r.IdempotencyKey, ct);
        if (existing is not null)
        {
            if (existing.PurchaserUserId != userId || existing.PromotionPackagePlanId != r.PlanId) return ServiceResult<PromotionShopActivationDto>.Failure("Idempotency açarı başqa sorğu üçün istifadə olunub.");
            return ServiceResult<PromotionShopActivationDto>.Success(ToReplay(existing));
        }
        var plan=await _db.PromotionPackagePlans.AsNoTracking().Include(x=>x.PromotionPackage).FirstOrDefaultAsync(x=>x.Id==r.PlanId&&x.IsActive&&!x.IsDeleted&&x.PromotionPackage.IsActive&&!x.PromotionPackage.IsDeleted,ct);
        if(plan is null)return ServiceResult<PromotionShopActivationDto>.Failure("Aktiv plan tapılmadı.");var package=plan.PromotionPackage;
        if (!package.IsFreeCurrently) return ServiceResult<PromotionShopActivationDto>.Failure(PaymentDisabled);
        var seller = await _db.SellerProfiles.FirstOrDefaultAsync(x => x.OwnerUserId == userId && !x.IsDeleted, ct);
        var listingId = r.ListingId ?? r.SelectedListingIds?.FirstOrDefault();
        var type = ResolveType(package);
        if(type=="StoreSeller"&&seller is null)return ServiceResult<PromotionShopActivationDto>.Failure("Mağaza paketi üçün əvvəl mağaza profili yaratmalısınız.");
        if (type is "AutoBump" or "ListingPromotion" && !listingId.HasValue) return ServiceResult<PromotionShopActivationDto>.Failure("Elan seçilməlidir.");
        var listing = listingId.HasValue ? await _db.Listings.FirstOrDefaultAsync(x => x.Id == listingId && x.OwnerUserId == userId && !x.IsDeleted, ct) : null;
        if (listingId.HasValue && listing is null) return ServiceResult<PromotionShopActivationDto>.Failure("Elan tapılmadı və ya sizə aid deyil.");

        await using var tx = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var now = DateTime.UtcNow;
        var currency=await _db.Currencies.AsNoTracking().Where(x=>x.Id==plan.CurrencyId).Select(x=>x.Code).FirstOrDefaultAsync(ct)??"AZN";
        var purchase = new PromotionPurchase { PurchaserUserId=userId,SellerProfileId=seller?.Id,TargetType=package.TargetType,TargetListingId=listingId,TargetSellerProfileId=seller?.Id,PromotionPackageId=package.Id,PromotionPackagePlanId=plan.Id,PackageCodeSnapshot=package.Code,PackageNameSnapshot=package.Name,PackageTypeSnapshot=package.PackageType,PlanCodeSnapshot=plan.Code,PlanLabelSnapshot=plan.Label,TargetTypeSnapshot=package.TargetType,PriceSnapshot=plan.Price,CurrencySnapshot=currency,DurationDaysSnapshot=plan.DurationDays,ManualBumpCreditAmountSnapshot=plan.ManualBumpCreditAmount,AutoBumpIntervalMinutesSnapshot=plan.AutoBumpIntervalMinutes,AutoBumpMaxCountSnapshot=plan.AutoBumpMaxCount,EnablesVipSnapshot=plan.EnablesVip,EnablesPremiumSnapshot=plan.EnablesPremium,EnablesSearchBoostSnapshot=plan.EnablesSearchBoost,MakesFeaturedSnapshot=plan.MakesFeatured,HighlightsListingSnapshot=plan.HighlightsListing,MovesToTopSnapshot=package.MovesToTop,Status="FulfilledFree",IdempotencyKey=r.IdempotencyKey,FulfilledAt=now };
        _db.PromotionPurchases.Add(purchase); await _db.SaveChangesAsync(ct);
        int? entitlementId;
        try
        {
            if (type == "ManualBump") entitlementId = await GrantCreditsAsync(seller?.Id, userId, package,plan,purchase,ct);
            else if (type == "AutoBump") entitlementId = await ActivateAutoBumpAsync(seller?.Id,userId,listing!,package,plan,purchase,now,ct);
            else if (type == "StoreSeller") entitlementId = await ActivateStoreAsync(seller!.Id,userId,package,plan,purchase,now,ct);
            else entitlementId = await RequestListingPromotionAsync(userId,listing!,package,purchase,ct);
        }
        catch (InvalidOperationException ex)
        {
            await tx.RollbackAsync(ct);
            return ServiceResult<PromotionShopActivationDto>.Failure(ex.Message);
        }
        catch (DbUpdateException)
        {
            await tx.RollbackAsync(ct);
            return ServiceResult<PromotionShopActivationDto>.Failure("Plan aktivləşdirilərkən məlumat uyğunluğu xətası baş verdi.");
        }
        purchase.AdminNote = $"{type}:{entitlementId}";
        await _db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        return ServiceResult<PromotionShopActivationDto>.Success(new PromotionShopActivationDto { PurchaseId=purchase.Id,EntitlementType=type,EntitlementId=entitlementId,Message="Paket təhlükəsiz şəkildə aktivləşdirildi." });
    }

    private async Task<int> GrantCreditsAsync(int? sellerId,int userId,PromotionPackage p,PromotionPackagePlan plan,PromotionPurchase purchase,CancellationToken ct)
    {
        var qty=plan.ManualBumpCreditAmount.GetValueOrDefault(); if(qty<=0) throw new InvalidOperationException("Plan kredit miqdarı qeyd olunmayıb.");
        var account=sellerId.HasValue
            ?await _db.PromotionCreditAccounts.FromSqlInterpolated($"SELECT *, xmin FROM \"PromotionCreditAccounts\" WHERE \"SellerProfileId\"={sellerId.Value} AND \"CreditType\"={CreditType} FOR UPDATE").SingleOrDefaultAsync(ct)
            :await _db.PromotionCreditAccounts.FromSqlInterpolated($"SELECT *, xmin FROM \"PromotionCreditAccounts\" WHERE \"OwnerUserId\"={userId} AND \"SellerProfileId\" IS NULL AND \"CreditType\"={CreditType} FOR UPDATE").SingleOrDefaultAsync(ct);
        if(account is null){account=new PromotionCreditAccount{OwnerUserId=sellerId.HasValue?null:userId,SellerProfileId=sellerId,CreditType=CreditType};_db.PromotionCreditAccounts.Add(account);await _db.SaveChangesAsync(ct);} account.Balance+=qty;
        var ledger=new PromotionCreditLedgerEntry{PromotionCreditAccountId=account.Id,PromotionPurchaseId=purchase.Id,EntryType="Grant",QuantitySigned=qty,BalanceAfter=account.Balance,IdempotencyKey=$"shop:{purchase.Id}:credit",ActorUserId=userId,Reason=$"Promotion shop: {p.Name} · {plan.Label}"};_db.PromotionCreditLedgerEntries.Add(ledger);await _db.SaveChangesAsync(ct);return ledger.Id;
    }
    private async Task<int> ActivateAutoBumpAsync(int? sellerId,int userId,AutoParts.Core.Entities.Listings.Listing listing,PromotionPackage p,PromotionPackagePlan plan,PromotionPurchase purchase,DateTime now,CancellationToken ct)
    {
        if(listing.Status!=ListingStatus.Approved||listing.ExpiresAt<=now)throw new InvalidOperationException("Yalnız aktiv təsdiqlənmiş elan seçilə bilər.");
        if(await _db.ListingAutoBumpSubscriptions.AnyAsync(x=>x.ListingId==listing.Id&&x.Status=="Active",ct))throw new InvalidOperationException("Bu elan üçün artıq aktiv Auto Bump mövcuddur.");
        var x=new ListingAutoBumpSubscription{ListingId=listing.Id,OwnerUserId=userId,SellerProfileId=sellerId,PromotionPackageId=p.Id,PromotionPurchaseId=purchase.Id,Status="Active",StartsAt=now,EndsAt=now.AddDays(plan.DurationDays??1),IntervalMinutes=plan.AutoBumpIntervalMinutes??60,MaxBumpCount=plan.AutoBumpMaxCount??1,NextRunAt=now};_db.ListingAutoBumpSubscriptions.Add(x);await _db.SaveChangesAsync(ct);return x.Id;
    }
    private async Task<int> ActivateStoreAsync(int sellerId,int userId,PromotionPackage p,PromotionPackagePlan plan,PromotionPurchase purchase,DateTime now,CancellationToken ct)
    {
        var active=await _db.SellerSubscriptions.FirstOrDefaultAsync(x=>x.SellerProfileId==sellerId&&x.PackageTypeSnapshot==p.PackageType&&x.Status=="Active"&&x.EndsAt>now,ct);if(active is not null)return active.Id;
        var x=new SellerSubscription{SellerProfileId=sellerId,PromotionPackageId=p.Id,PromotionPurchaseId=purchase.Id,Status="Active",IsActive=true,StartsAt=now,EndsAt=now.AddDays(plan.DurationDays??30),PackageCodeSnapshot=p.Code,PackageNameSnapshot=$"{p.Name} · {plan.Label}",PackageTypeSnapshot=p.PackageType,DurationDaysSnapshot=plan.DurationDays??30,StoreBadgeEnabled=plan.EnablesPremium,StoreFeaturedEnabled=plan.MakesFeatured,StorePriorityBoostEnabled=plan.EnablesPremium,MonthlyManualBumpCreditsSnapshot=plan.ManualBumpCreditAmount,DisplayPrioritySnapshot=p.DisplayPriority,AdminNote="Seller promotion shop"};_db.SellerSubscriptions.Add(x);await _db.SaveChangesAsync(ct);
        if(plan.ManualBumpCreditAmount is >0){await GrantCreditsAsync(sellerId,userId,p,plan,purchase,ct);x.GrantedManualBumpCreditsTotal=plan.ManualBumpCreditAmount.Value;x.LastCreditGrantAt=now;x.NextCreditGrantAt=now.AddMonths(1);await _db.SaveChangesAsync(ct);}return x.Id;
    }
    private async Task<int> RequestListingPromotionAsync(int userId,AutoParts.Core.Entities.Listings.Listing listing,PromotionPackage p,PromotionPurchase purchase,CancellationToken ct)
    {
        if(await _db.ListingPromotions.AnyAsync(x=>x.ListingId==listing.Id&&x.PromotionPackageId==p.Id&&!x.IsDeleted&&(x.PromotionStatus=="Pending"||x.PromotionStatus=="Active"),ct))throw new InvalidOperationException("Bu paket üçün aktiv və ya gözləyən promosyon artıq mövcuddur.");
        var x=new ListingPromotion{ListingId=listing.Id,PromotionPackageId=p.Id,PromotionStatus="Pending",RequestedByUserId=userId,IsFree=true,IsActive=false};_db.ListingPromotions.Add(x);await _db.SaveChangesAsync(ct);return x.Id;
    }
    private static string ResolveType(PromotionPackage p){var t=p.PackageType.ToLowerInvariant();var target=p.TargetType.ToLowerInvariant();if(target is "seller" or "seller_profile" or "store"||t.Contains("store")||t.Contains("sellerplan"))return "StoreSeller";if(p.ManualBumpCreditAmount is >0||t.Contains("manual")||t=="bump")return "ManualBump";if(p.AutoBumpIntervalMinutes is >0||t.Contains("autobump"))return "AutoBump";return "ListingPromotion";}
    private static string EffectiveStatus(string status,DateTime? endsAt,DateTime now)=>status=="Active"&&endsAt<=now?"Expired":status;
    private static string StatusLabel(string status)=>status switch{"Active"=>"Aktiv","Pending"=>"Admin təsdiqi gözləyir","Rejected"=>"Rədd edildi","Expired"=>"Bitib","Cancelled"=>"Ləğv edildi","Suspended"=>"Dayandırılıb","Completed"=>"Tamamlandı",_=>status};
    private static PromotionShopActivationDto ToReplay(PromotionPurchase x){var bits=(x.AdminNote??"Unknown:").Split(':',2);return new PromotionShopActivationDto{PurchaseId=x.Id,EntitlementType=bits[0],EntitlementId=bits.Length>1&&int.TryParse(bits[1],out var id)?id:null,WasIdempotentReplay=true,Message="Sorğu daha əvvəl icra olunub; təkrar aktivləşdirmə edilmədi."};}

    private PromotionShopPackageDto MapPackage(PromotionPackage p,IReadOnlyDictionary<int,string> currencies)
    {
        var benefits=new List<string>();if(p.PackageType.Equals("ManualBump",StringComparison.OrdinalIgnoreCase))benefits.Add("Hər istifadə 1 haqq çıxır");if(p.PackageType.Equals("AutoBump",StringComparison.OrdinalIgnoreCase))benefits.Add("Avtomatik elan qaldırma");if(p.EnablesVip||p.MakesVip)benefits.Add("VIP nişanı və bloku");if(p.EnablesPremium)benefits.Add("Premium nişanı və bloku");if(p.EnablesSearchBoost)benefits.Add("Axtarış üstünlüyü");if(p.TargetType is "seller_profile" or "store")benefits.Add("Mağaza prioriteti");
        return new PromotionShopPackageDto{Id=p.Id,Code=p.Code,Name=p.Name,PackageType=p.PackageType,TargetType=p.TargetType,Description=p.Description,Benefits=benefits,DisplayPriority=p.DisplayPriority,AllowedSellerType=p.AllowedSellerType,Status="Active",Plans=p.Plans.OrderBy(x=>x.DisplayOrder).Select(x=>new PromotionShopPlanDto{Id=x.Id,Code=x.Code,Label=x.Label,Price=x.Price,Currency=currencies.GetValueOrDefault(x.CurrencyId,"AZN"),DurationDays=x.DurationDays,ManualBumpCreditAmount=x.ManualBumpCreditAmount,AutoBumpIntervalMinutes=x.AutoBumpIntervalMinutes,AutoBumpMaxCount=x.AutoBumpMaxCount,EnablesVip=x.EnablesVip,EnablesPremium=x.EnablesPremium,EnablesSearchBoost=x.EnablesSearchBoost,MakesFeatured=x.MakesFeatured,HighlightsListing=x.HighlightsListing,IsPopular=x.IsPopular,IsRecommended=x.IsRecommended,Notes=x.Notes,DisabledReason=p.IsFreeCurrently?null:PaymentDisabled}).ToList()};
    }
}
