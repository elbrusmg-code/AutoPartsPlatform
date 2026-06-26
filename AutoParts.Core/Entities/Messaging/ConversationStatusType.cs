using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Messaging;

public class ConversationStatusType : SoftDeleteEntity
{
    // Example: active, archived, blocked, deleted
    public string Code { get; set; } = null!;

    // Default display name. Later translations can be added.
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsSystem { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
}
