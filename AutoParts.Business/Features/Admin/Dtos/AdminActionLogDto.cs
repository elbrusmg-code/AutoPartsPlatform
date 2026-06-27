namespace AutoParts.Business.Features.Admin.Dtos;

public class AdminActionLogDto
{
    public int Id { get; set; }
    public int? AdminUserId { get; set; }
    public string? ActionCode { get; set; }
    public string? EntityName { get; set; }
    public int? EntityId { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}
