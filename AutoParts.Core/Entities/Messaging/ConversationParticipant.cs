using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Messaging;

public class ConversationParticipant : BaseEntity
{
    public int ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;

    // Later this can reference AppUser.
    public int UserId { get; set; }

    public bool IsMuted { get; set; }
    public bool IsArchived { get; set; }

    public DateTime? LastReadAt { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
