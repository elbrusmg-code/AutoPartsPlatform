namespace AutoParts.Business.Features.Messaging.Dtos;

public class MarkConversationReadRequest
{
    public int ConversationId { get; set; }
    public int UserId { get; set; }
}
