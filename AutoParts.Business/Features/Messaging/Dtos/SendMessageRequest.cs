namespace AutoParts.Business.Features.Messaging.Dtos;

public class SendMessageRequest
{
    public int ConversationId { get; set; }
    public int SenderUserId { get; set; }

    public string? Body { get; set; }
    public List<MessageAttachmentInputDto> Attachments { get; set; } = new();
}
