namespace AutoParts.Business.Features.Messaging.Dtos;

public class MessageDto
{
    public int Id { get; set; }
    public int ConversationId { get; set; }
    public int SenderUserId { get; set; }

    public string? Body { get; set; }
    public string? MessageType { get; set; }

    public DateTime? DeliveredAt { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<MessageAttachmentDto> Attachments { get; set; } = new();
}
