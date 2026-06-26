using AutoParts.Core.Common;
using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Requests;
using AutoParts.Core.Entities.Sellers;

namespace AutoParts.Core.Entities.Messaging;

public class Conversation : SoftDeleteEntity
{
    // Later these can reference AppUser.
    public int BuyerUserId { get; set; }
    public int? SellerUserId { get; set; }

    public int? SellerProfileId { get; set; }
    public SellerProfile? SellerProfile { get; set; }

    // Conversation can be linked to a listing.
    public int? ListingId { get; set; }
    public Listing? Listing { get; set; }

    // Conversation can also be linked to a part request or seller offer later.
    public int? PartRequestId { get; set; }
    public PartRequest? PartRequest { get; set; }

    public int? SellerOfferId { get; set; }
    public SellerOffer? SellerOffer { get; set; }

    public int ConversationStatusTypeId { get; set; }
    public ConversationStatusType ConversationStatusType { get; set; } = null!;

    public string? Subject { get; set; }

    public DateTime? LastMessageAt { get; set; }
    public string? LastMessagePreview { get; set; }

    public bool IsBuyerArchived { get; set; }
    public bool IsSellerArchived { get; set; }

    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<ConversationParticipant> Participants { get; set; } = new List<ConversationParticipant>();
}
