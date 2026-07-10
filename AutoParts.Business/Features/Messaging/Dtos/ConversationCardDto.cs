namespace AutoParts.Business.Features.Messaging.Dtos;

public class ConversationCardDto
{
    public int Id { get; set; }

    public int? ListingId { get; set; }
    public string? ListingTitle { get; set; }
    public string? ListingSlug { get; set; }
    public string? ListingImageUrl { get; set; }

    public string? StatusCode { get; set; }

    public MessageDto? LastMessage { get; set; }
    public int UnreadCount { get; set; }
    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public List<ConversationParticipantDto> Participants { get; set; } = new();
}
