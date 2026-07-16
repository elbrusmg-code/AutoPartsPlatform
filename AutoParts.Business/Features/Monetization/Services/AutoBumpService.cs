using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Monetization.Dtos;
using AutoParts.Business.Features.Monetization.Interfaces;
using AutoParts.Core.Entities.Admin;
using AutoParts.Core.Entities.Promotions;
using AutoParts.Core.Enums;
using AutoParts.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Monetization.Services;

public sealed class AutoBumpService : IAutoBumpService
{
    private static readonly int[] AllowedIntervals = [30, 60, 120, 180, 240, 360, 480, 1440];
    private readonly AutoPartsDbContext _db;
    public AutoBumpService(AutoPartsDbContext db) => _db = db;

    public async Task<ServiceResult<AutoBumpSubscriptionDto>> ActivateAsync(ActivateAutoBumpRequest r, CancellationToken ct = default)
    {
        if (!AllowedIntervals.Contains(r.IntervalMinutes)) return ServiceResult<AutoBumpSubscriptionDto>.Failure("Interval 30, 60, 120, 240, 480 və ya 1440 dəqiqə olmalıdır.");
        if (r.DurationDays <= 0 || r.MaxBumpCount <= 0) return ServiceResult<AutoBumpSubscriptionDto>.Failure("Müddət və maksimum bump sayı 0-dan böyük olmalıdır.");
        if (string.IsNullOrWhiteSpace(r.Reason)) return ServiceResult<AutoBumpSubscriptionDto>.Failure("Səbəb tələb olunur.");
        var listing = await _db.Listings.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.ListingId && !x.IsDeleted, ct);
        if (listing is null || listing.Status != ListingStatus.Approved || listing.ExpiresAt <= DateTime.UtcNow || !listing.OwnerUserId.HasValue)
            return ServiceResult<AutoBumpSubscriptionDto>.Failure("Yalnız aktiv, təsdiqlənmiş satıcı elanı üçün Auto Bump aktiv edilə bilər.");
        if (await _db.ListingAutoBumpSubscriptions.AnyAsync(x => x.ListingId == r.ListingId && x.Status == "Active", ct))
            return ServiceResult<AutoBumpSubscriptionDto>.Failure("Bu elan üçün artıq aktiv Auto Bump mövcuddur.");
        if (r.PackageId.HasValue)
        {
            var package = await _db.PromotionPackages.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.PackageId && !x.IsDeleted, ct);
            if (package is null || !package.IsActive || !string.Equals(package.PackageType, "AutoBump", StringComparison.OrdinalIgnoreCase))
                return ServiceResult<AutoBumpSubscriptionDto>.Failure("Paket aktiv AutoBump paketi deyil.");
        }
        var now = DateTime.UtcNow;
        var entity = new ListingAutoBumpSubscription
        {
            ListingId = listing.Id, OwnerUserId = listing.OwnerUserId, SellerProfileId = listing.SellerProfileId, PromotionPackageId = r.PackageId,
            StartsAt = now, EndsAt = now.AddDays(r.DurationDays), IntervalMinutes = r.IntervalMinutes,
            MaxBumpCount = r.MaxBumpCount, NextRunAt = r.StartImmediately ? now : now.AddMinutes(r.IntervalMinutes), Status = "Active"
        };
        _db.ListingAutoBumpSubscriptions.Add(entity);
        await _db.SaveChangesAsync(ct);
        _db.AdminActionLogs.Add(new AdminActionLog { AdminUserId = r.AdminUserId, ActionCode = "auto_bump_activated", TargetEntityName = nameof(ListingAutoBumpSubscription), TargetEntityId = entity.Id, Reason = r.Reason, Description = $"Listing #{r.ListingId}; {r.IntervalMinutes} dəq.; max {r.MaxBumpCount}" });
        await _db.SaveChangesAsync(ct);
        return ServiceResult<AutoBumpSubscriptionDto>.Success(await GetDtoQuery().SingleAsync(x => x.Id == entity.Id, ct));
    }

    public async Task<ServiceResult<AutoBumpSubscriptionDto>> ChangeStatusAsync(int id, string action, AutoBumpActionRequest r, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(r.Reason)) return ServiceResult<AutoBumpSubscriptionDto>.Failure("Səbəb tələb olunur.");
        var item = await _db.ListingAutoBumpSubscriptions.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (item is null) return ServiceResult<AutoBumpSubscriptionDto>.Failure("Auto Bump abunəliyi tapılmadı.");
        var now = DateTime.UtcNow;
        switch (action.ToLowerInvariant())
        {
            case "cancel": item.Status = "Cancelled"; item.CancelledAt = now; item.CancelReason = r.Reason; break;
            case "suspend" when item.Status == "Active": item.Status = "Suspended"; item.LastError = r.Reason; break;
            case "resume" when item.Status == "Suspended":
                if (item.EndsAt <= now || item.CompletedBumpCount >= item.MaxBumpCount) return ServiceResult<AutoBumpSubscriptionDto>.Failure("Bitmiş abunəlik davam etdirilə bilməz.");
                if (await _db.ListingAutoBumpSubscriptions.AnyAsync(x => x.ListingId == item.ListingId && x.Status == "Active" && x.Id != item.Id, ct)) return ServiceResult<AutoBumpSubscriptionDto>.Failure("Bu elan üçün başqa aktiv Auto Bump mövcuddur.");
                item.Status = "Active"; item.NextRunAt = item.NextRunAt <= now ? now : item.NextRunAt; item.LastError = null; break;
            default: return ServiceResult<AutoBumpSubscriptionDto>.Failure("Bu status əməliyyatı mümkün deyil.");
        }
        _db.AdminActionLogs.Add(new AdminActionLog { AdminUserId = r.AdminUserId, ActionCode = $"auto_bump_{action.ToLowerInvariant()}", TargetEntityName = nameof(ListingAutoBumpSubscription), TargetEntityId = id, Reason = r.Reason });
        await _db.SaveChangesAsync(ct);
        return ServiceResult<AutoBumpSubscriptionDto>.Success(await GetDtoQuery().SingleAsync(x => x.Id == id, ct));
    }

    public async Task<ServiceResult<List<AutoBumpSubscriptionDto>>> GetAdminSubscriptionsAsync(CancellationToken ct = default) => ServiceResult<List<AutoBumpSubscriptionDto>>.Success(await GetDtoQuery().OrderByDescending(x => x.Id).Take(200).ToListAsync(ct));
    public async Task<ServiceResult<List<AutoBumpWorkerRunDto>>> GetWorkerRunsAsync(CancellationToken ct = default) => ServiceResult<List<AutoBumpWorkerRunDto>>.Success(await _db.PromotionWorkerRuns.AsNoTracking().OrderByDescending(x => x.Id).Take(100).Select(x => new AutoBumpWorkerRunDto { Id=x.Id, StartedAt=x.StartedAt, CompletedAt=x.CompletedAt, ClaimedCount=x.ClaimedCount, SucceededCount=x.SucceededCount, SkippedCount=x.SkippedCount, FailedCount=x.FailedCount, HostName=x.HostName, ErrorSummary=x.ErrorSummary }).ToListAsync(ct));
    public async Task<ServiceResult<List<AutoBumpSubscriptionDto>>> GetMineAsync(int userId, CancellationToken ct = default) => ServiceResult<List<AutoBumpSubscriptionDto>>.Success(await GetDtoQuery().Where(x => x.OwnerUserId == userId || _db.SellerProfiles.Any(s => s.Id == x.SellerProfileId && s.OwnerUserId == userId)).OrderByDescending(x => x.Id).ToListAsync(ct));

    public async Task<AutoBumpRunResultDto> RunDueAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var run = new PromotionWorkerRun { StartedAt = now, HostName = Environment.MachineName };
        _db.PromotionWorkerRuns.Add(run); await _db.SaveChangesAsync(ct);
        var ids = await _db.ListingAutoBumpSubscriptions.AsNoTracking().Where(x => x.Status == "Active" && (x.EndsAt <= now || x.NextRunAt <= now)).OrderBy(x => x.NextRunAt).Select(x => x.Id).Take(100).ToListAsync(ct);
        foreach (var id in ids)
        {
            try
            {
                _db.ChangeTracker.Clear();
                await using var tx = await _db.Database.BeginTransactionAsync(ct);
                var sub = await _db.ListingAutoBumpSubscriptions.FromSqlInterpolated($"SELECT * FROM \"ListingAutoBumpSubscriptions\" WHERE \"Id\" = {id} FOR UPDATE SKIP LOCKED").SingleOrDefaultAsync(ct);
                if (sub is null || sub.Status != "Active" || sub.LastWorkerRunId == run.Id) { await tx.RollbackAsync(ct); continue; }
                run.ClaimedCount++; sub.LastWorkerRunId = run.Id;
                if (sub.EndsAt <= now) { sub.Status = "Expired"; run.SkippedCount++; await _db.SaveChangesAsync(ct); await tx.CommitAsync(ct); continue; }
                if (sub.StartsAt > now || sub.NextRunAt > now || sub.CompletedBumpCount >= sub.MaxBumpCount) { run.SkippedCount++; await _db.SaveChangesAsync(ct); await tx.CommitAsync(ct); continue; }
                var listing = await _db.Listings.FirstOrDefaultAsync(x => x.Id == sub.ListingId && !x.IsDeleted, ct);
                if (listing is null || listing.Status != ListingStatus.Approved || listing.ExpiresAt <= now)
                { sub.Status = "Suspended"; sub.LastError = "Elan aktiv və təsdiqlənmiş deyil."; run.SkippedCount++; await _db.SaveChangesAsync(ct); await tx.CommitAsync(ct); continue; }
                var previous = listing.LastBumpedAt;
                listing.LastBumpedAt = now;
                var bump = new PromotionBumpEvent { ListingId = listing.Id, SellerProfileId = sub.SellerProfileId, PromotionPurchaseId = sub.PromotionPurchaseId, AutoBumpSubscriptionId = sub.Id, WorkerRunId = run.Id, Source = "Auto", BumpedAt = now, PreviousLastBumpedAt = previous, NewLastBumpedAt = now, Outcome = "Succeeded", IdempotencyKey = $"auto:{sub.Id}:{sub.CompletedBumpCount + 1}" };
                _db.PromotionBumpEvents.Add(bump); await _db.SaveChangesAsync(ct);
                sub.CompletedBumpCount++; sub.LastRunAt = now; sub.LastBumpEventId = bump.Id; sub.FailureCount = 0; sub.LastError = null; sub.LeaseToken = null; sub.LeaseUntil = null;
                var next = sub.NextRunAt.AddMinutes(sub.IntervalMinutes); while (next <= now) next = next.AddMinutes(sub.IntervalMinutes); sub.NextRunAt = next;
                if (sub.CompletedBumpCount >= sub.MaxBumpCount) sub.Status = "Completed";
                run.SucceededCount++; await _db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
            }
            catch (Exception ex)
            {
                run.FailedCount++; run.ErrorSummary = (run.ErrorSummary + $" #{id}: {ex.Message}").Trim();
                _db.ChangeTracker.Clear();
                await _db.ListingAutoBumpSubscriptions.Where(x => x.Id == id).ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.FailureCount, x => x.FailureCount + 1)
                    .SetProperty(x => x.LastError, ex.Message.Length > 1000 ? ex.Message[..1000] : ex.Message), ct);
            }
        }
        _db.ChangeTracker.Clear();
        var savedRun = await _db.PromotionWorkerRuns.SingleAsync(x => x.Id == run.Id, ct);
        savedRun.ClaimedCount=run.ClaimedCount; savedRun.SucceededCount=run.SucceededCount; savedRun.SkippedCount=run.SkippedCount; savedRun.FailedCount=run.FailedCount; savedRun.ErrorSummary=run.ErrorSummary; savedRun.CompletedAt=DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return new AutoBumpRunResultDto { WorkerRunId=run.Id, ClaimedCount=run.ClaimedCount, SucceededCount=run.SucceededCount, SkippedCount=run.SkippedCount, FailedCount=run.FailedCount };
    }

    private IQueryable<AutoBumpSubscriptionDto> GetDtoQuery() => _db.ListingAutoBumpSubscriptions.AsNoTracking().Select(x => new AutoBumpSubscriptionDto { Id=x.Id, ListingId=x.ListingId, ListingTitle=x.Listing.Title, ListingSlug=x.Listing.Slug, OwnerUserId=x.OwnerUserId, SellerProfileId=x.SellerProfileId, SellerName=x.SellerProfile==null?string.Empty:x.SellerProfile.Name, SellerSlug=x.SellerProfile==null?string.Empty:x.SellerProfile.Slug, PromotionPackageId=x.PromotionPackageId, Status=x.Status, IntervalMinutes=x.IntervalMinutes, MaxBumpCount=x.MaxBumpCount, CompletedBumpCount=x.CompletedBumpCount, StartsAt=x.StartsAt, EndsAt=x.EndsAt, NextRunAt=x.NextRunAt, LastRunAt=x.LastRunAt, LastBumpEventId=x.LastBumpEventId, LastBumpEventSource=x.LastBumpEvent == null ? null : x.LastBumpEvent.Source, FailureCount=x.FailureCount, LastError=x.LastError });
}
