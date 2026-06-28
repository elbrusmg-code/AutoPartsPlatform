namespace AutoParts.Business.Features.Admin.Dtos;

public class AdminModerationResultDto
{
    public int Id { get; set; }
    public string TargetType { get; set; } = string.Empty;
    public int? OwnerUserId { get; set; }
    public string? Status { get; set; }
    public string? ModerationStatus { get; set; }
}
