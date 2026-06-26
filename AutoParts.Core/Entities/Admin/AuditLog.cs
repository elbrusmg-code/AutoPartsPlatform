using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Admin;

public class AuditLog : BaseEntity
{
    // Later this can reference AppUser.
    public int? UserId { get; set; }

    public string EntityName { get; set; } = null!;
    public int? EntityId { get; set; }

    // Example: create, update, delete, soft_delete, approve, reject.
    public string ActionCode { get; set; } = null!;

    public string? OldValuesJson { get; set; }
    public string? NewValuesJson { get; set; }

    public string? ChangedColumns { get; set; }

    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
