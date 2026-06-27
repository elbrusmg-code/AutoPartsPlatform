namespace AutoParts.Business.Features.Admin.Dtos;

public class LogAdminActionRequest
{
    public int AdminUserId { get; set; }
    public string ActionCode { get; set; } = string.Empty;
    public string? EntityName { get; set; }
    public int? EntityId { get; set; }
    public string? Description { get; set; }
}
