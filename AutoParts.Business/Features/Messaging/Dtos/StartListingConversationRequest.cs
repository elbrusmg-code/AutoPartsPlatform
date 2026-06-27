namespace AutoParts.Business.Features.Messaging.Dtos;

public class StartListingConversationRequest
{
    public int ListingId { get; set; }
    public int BuyerUserId { get; set; }
    public int SellerUserId { get; set; }

    public string? InitialMessage { get; set; }
    public List<MessageAttachmentInputDto> Attachments { get; set; } = new();
}
