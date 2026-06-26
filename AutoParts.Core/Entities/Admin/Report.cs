using AutoParts.Core.Common;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Admin;

public class Report : SoftDeleteEntity
{
    // Later this can reference AppUser.
    public int? ReporterUserId { get; set; }

    public string? ReporterName { get; set; }
    public string? ReporterPhoneNumber { get; set; }
    public string? ReporterEmail { get; set; }

    public int ReportReasonTypeId { get; set; }
    public ReportReasonType ReportReasonType { get; set; } = null!;

    // Example: Listing, SellerProfile, Message, PartRequest, SellerOffer.
    public string TargetEntityName { get; set; } = null!;

    public int TargetEntityId { get; set; }

    public string? Description { get; set; }

    public ModerationStatus Status { get; set; } = ModerationStatus.Pending;

    public int? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNote { get; set; }

    public ICollection<ReportStatusHistory> StatusHistories { get; set; } = new List<ReportStatusHistory>();
}
