namespace AutoParts.Business.Features.Admin.Dtos;

public class AuditLogDto
{
    public int Id { get; set; }
    public string? EntityName { get; set; }
    public int? EntityId { get; set; }
    public string? ActionCode { get; set; }
    public int? UserId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public DateTime CreatedAt { get; set; }
}
