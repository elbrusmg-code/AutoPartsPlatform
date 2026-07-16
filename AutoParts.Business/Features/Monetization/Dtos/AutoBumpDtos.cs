namespace AutoParts.Business.Features.Monetization.Dtos;

public class ActivateAutoBumpRequest
{
    public int ListingId { get; set; }
    public int? PackageId { get; set; }
    public int IntervalMinutes { get; set; }
    public int DurationDays { get; set; }
    public int MaxBumpCount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool StartImmediately { get; set; }
    public int AdminUserId { get; set; }
}

public class AutoBumpActionRequest { public string Reason { get; set; } = string.Empty; public int AdminUserId { get; set; } }

public class AutoBumpSubscriptionDto
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public string ListingTitle { get; set; } = string.Empty;
    public string ListingSlug { get; set; } = string.Empty;
    public int? OwnerUserId { get; set; }
    public int? SellerProfileId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public string SellerSlug { get; set; } = string.Empty;
    public int? PromotionPackageId { get; set; }
    public string Status { get; set; } = string.Empty;
    public int IntervalMinutes { get; set; }
    public int MaxBumpCount { get; set; }
    public int CompletedBumpCount { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public DateTime NextRunAt { get; set; }
    public DateTime? LastRunAt { get; set; }
    public int? LastBumpEventId { get; set; }
    public string? LastBumpEventSource { get; set; }
    public int FailureCount { get; set; }
    public string? LastError { get; set; }
}

public class AutoBumpWorkerRunDto
{
    public int Id { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int ClaimedCount { get; set; }
    public int SucceededCount { get; set; }
    public int SkippedCount { get; set; }
    public int FailedCount { get; set; }
    public string? HostName { get; set; }
    public string? ErrorSummary { get; set; }
}

public class AutoBumpRunResultDto { public int WorkerRunId { get; set; } public int ClaimedCount { get; set; } public int SucceededCount { get; set; } public int SkippedCount { get; set; } public int FailedCount { get; set; } }
