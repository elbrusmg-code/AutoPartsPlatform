using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Messaging;

public class Message : SoftDeleteEntity
{
    public int ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;

    // Later this can reference AppUser.
    public int SenderUserId { get; set; }

    public int MessageTypeId { get; set; }
    public MessageType MessageType { get; set; } = null!;

    public string? Body { get; set; }

    public bool IsSystemMessage { get; set; }

    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeliveredAt { get; set; }
    public DateTime? ReadAt { get; set; }

    public ICollection<MessageAttachment> Attachments { get; set; } = new List<MessageAttachment>();
}
