using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Sellers;

public class SellerProfileType : SoftDeleteEntity
{
    // Example: store, auto_service, salvage_yard, official_dealer, individual
    public string Code { get; set; } = null!;

    // Default display name. Later translations can be added.
    public string Name { get; set; } = null!;

    public string? Description { get; set; }
    public string? IconUrl { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<SellerProfile> SellerProfiles { get; set; } = new List<SellerProfile>();
}
