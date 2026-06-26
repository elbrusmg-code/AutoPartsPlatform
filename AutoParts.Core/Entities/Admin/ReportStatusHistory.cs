using AutoParts.Core.Common;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Admin;

public class ReportStatusHistory : BaseEntity
{
    public int ReportId { get; set; }
    public Report Report { get; set; } = null!;

    public ModerationStatus OldStatus { get; set; }
    public ModerationStatus NewStatus { get; set; }

    public string? Reason { get; set; }

    public int? ChangedByUserId { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
