using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Sellers;

public class SellerWorkingHour : SoftDeleteEntity
{
    public int SellerProfileId { get; set; }
    public SellerProfile SellerProfile { get; set; } = null!;

    // 1 = Monday, 7 = Sunday
    public int DayOfWeek { get; set; }

    public TimeSpan? OpensAt { get; set; }
    public TimeSpan? ClosesAt { get; set; }

    public bool IsClosed { get; set; }
}
