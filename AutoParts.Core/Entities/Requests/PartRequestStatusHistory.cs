using AutoParts.Core.Common;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Requests;

public class PartRequestStatusHistory : BaseEntity
{
    public int PartRequestId { get; set; }
    public PartRequest PartRequest { get; set; } = null!;

    public PartRequestStatus OldStatus { get; set; }
    public PartRequestStatus NewStatus { get; set; }

    public string? Reason { get; set; }

    public int? ChangedByUserId { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
