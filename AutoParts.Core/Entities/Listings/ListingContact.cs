using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Listings;

public class ListingContact : SoftDeleteEntity
{
    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;

    // For guest listings and fallback contact information.
    public string ContactName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string? WhatsAppNumber { get; set; }
    public string? Email { get; set; }

    public bool ShowPhoneNumber { get; set; } = true;
    public bool AllowWhatsApp { get; set; } = true;
    public bool AllowInternalMessages { get; set; } = true;
}
