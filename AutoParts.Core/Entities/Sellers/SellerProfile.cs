using AutoParts.Core.Common;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Sellers;

public class SellerProfile : SoftDeleteEntity
{
    // Later this can reference AppUser.
    public int? OwnerUserId { get; set; }

    public int SellerProfileTypeId { get; set; }
    public SellerProfileType SellerProfileType { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string? Description { get; set; }

    public string? LogoUrl { get; set; }
    public string? CoverImageUrl { get; set; }

    public string PhoneNumber { get; set; } = null!;
    public string? WhatsAppNumber { get; set; }
    public string? Email { get; set; }

    public string? WebsiteUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? TikTokUrl { get; set; }

    public int? CityId { get; set; }
    public City? City { get; set; }

    public string? AddressLine { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public ModerationStatus Status { get; set; } = ModerationStatus.Pending;

    public bool IsVerified { get; set; }
    public bool IsPremium { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime? ApprovedAt { get; set; }
    public int? ApprovedByUserId { get; set; }

    public DateTime? RejectedAt { get; set; }
    public int? RejectedByUserId { get; set; }
    public string? RejectionReason { get; set; }

    public int ViewCount { get; set; }
    public int WhatsAppClickCount { get; set; }
    public int PhoneClickCount { get; set; }

    public ICollection<SellerBranch> Branches { get; set; } = new List<SellerBranch>();
    public ICollection<SellerWorkingHour> WorkingHours { get; set; } = new List<SellerWorkingHour>();
    public ICollection<SellerBrand> Brands { get; set; } = new List<SellerBrand>();
    public ICollection<SellerProfileStatusHistory> StatusHistories { get; set; } = new List<SellerProfileStatusHistory>();
}
