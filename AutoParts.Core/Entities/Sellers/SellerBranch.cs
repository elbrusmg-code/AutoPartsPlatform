using AutoParts.Core.Common;
using AutoParts.Core.Entities.Common;

namespace AutoParts.Core.Entities.Sellers;

public class SellerBranch : SoftDeleteEntity
{
    public int SellerProfileId { get; set; }
    public SellerProfile SellerProfile { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int? CityId { get; set; }
    public City? City { get; set; }

    public string? AddressLine { get; set; }
    public string? PhoneNumber { get; set; }
    public string? WhatsAppNumber { get; set; }

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public bool IsMain { get; set; }
    public bool IsActive { get; set; } = true;
}
