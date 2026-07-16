using AutoParts.Core.Common;
using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Sellers;

namespace AutoParts.Core.Entities.Promotions;

public class ListingAutoBumpSubscription : AuditableEntity
{
    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;
    public int? OwnerUserId { get; set; }
    public int? SellerProfileId { get; set; }
    public SellerProfile? SellerProfile { get; set; }
    public int? PromotionPackageId { get; set; }
    public PromotionPackage? PromotionPackage { get; set; }
    public int? PromotionPurchaseId { get; set; }
    public PromotionPurchase? PromotionPurchase { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public int IntervalMinutes { get; set; }
    public int MaxBumpCount { get; set; }
    public int CompletedBumpCount { get; set; }
    public DateTime NextRunAt { get; set; }
    public DateTime? LastRunAt { get; set; }
    public int? LastBumpEventId { get; set; }
    public PromotionBumpEvent? LastBumpEvent { get; set; }
    public int FailureCount { get; set; }
    public string? LastError { get; set; }
    public string? LeaseToken { get; set; }
    public DateTime? LeaseUntil { get; set; }
    public int? LastWorkerRunId { get; set; }
    public PromotionWorkerRun? LastWorkerRun { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancelReason { get; set; }
}
