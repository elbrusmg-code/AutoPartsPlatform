using AutoParts.Core.Common;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Sellers;

public class SellerProfileStatusHistory : BaseEntity
{
    public int SellerProfileId { get; set; }
    public SellerProfile SellerProfile { get; set; } = null!;

    public ModerationStatus OldStatus { get; set; }
    public ModerationStatus NewStatus { get; set; }

    public string? Reason { get; set; }

    public int? ChangedByUserId { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
