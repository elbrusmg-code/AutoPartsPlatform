namespace AutoParts.Business.Features.Messaging.Dtos;

public class ConversationParticipantDto
{
    public int UserId { get; set; }
    public string? DisplayName { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime? LastReadAt { get; set; }
}
