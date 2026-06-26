using AutoParts.Core.Common;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Requests;

public class SellerOffer : SoftDeleteEntity
{
    public int PartRequestId { get; set; }
    public PartRequest PartRequest { get; set; } = null!;

    public int SellerProfileId { get; set; }
    public SellerProfile SellerProfile { get; set; } = null!;

    public string Title { get; set; } = null!;
    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int CurrencyId { get; set; }
    public Currency Currency { get; set; } = null!;

    // Example: new, used original, aftermarket. Keep as string for now.
    public string? ConditionName { get; set; }

    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }

    public bool IsAvailableNow { get; set; } = true;
    public bool HasWarranty { get; set; }
    public string? WarrantyNote { get; set; }

    public bool CanDeliver { get; set; }
    public string? DeliveryNote { get; set; }

    public SellerOfferStatus Status { get; set; } = SellerOfferStatus.Pending;

    public DateTime? ExpiresAt { get; set; }

    public ICollection<SellerOfferImage> Images { get; set; } = new List<SellerOfferImage>();
}
