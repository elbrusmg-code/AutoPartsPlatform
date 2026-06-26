using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Messaging;

public class MessageAttachment : SoftDeleteEntity
{
    public int MessageId { get; set; }
    public Message Message { get; set; } = null!;

    public string Url { get; set; } = null!;
    public string? PublicId { get; set; }

    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public long? SizeInBytes { get; set; }

    public bool IsImage { get; set; }
}
