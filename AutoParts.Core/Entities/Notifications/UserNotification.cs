using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Notifications;

public class UserNotification : AuditableEntity
{
    public int UserId { get; set; }

    public string TypeCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Message { get; set; }

    public string? TargetType { get; set; }
    public int? TargetId { get; set; }
    public string? Url { get; set; }

    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
}
