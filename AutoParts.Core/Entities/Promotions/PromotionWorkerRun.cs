using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Promotions;

public class PromotionWorkerRun : BaseEntity
{
    public string WorkerType { get; set; } = "AutoBump";
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int ClaimedCount { get; set; }
    public int SucceededCount { get; set; }
    public int SkippedCount { get; set; }
    public int FailedCount { get; set; }
    public string? HostName { get; set; }
    public string? ErrorSummary { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
