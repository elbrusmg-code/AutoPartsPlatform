using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Messaging;

public class MessageType : SoftDeleteEntity
{
    // Example: text, image, file, system, offer
    public string Code { get; set; } = null!;

    // Default display name. Later translations can be added.
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool AllowsBody { get; set; } = true;
    public bool AllowsAttachments { get; set; }
    public bool IsSystem { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
