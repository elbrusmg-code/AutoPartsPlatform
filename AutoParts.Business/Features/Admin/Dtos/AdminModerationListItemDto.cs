namespace AutoParts.Business.Features.Admin.Dtos;

public class AdminModerationListItemDto
{
    public int Id { get; set; }
    public string TargetType { get; set; } = string.Empty;

    public string? Title { get; set; }
    public string? OwnerName { get; set; }
    public int? OwnerUserId { get; set; }

    public string? Status { get; set; }
    public string? ModerationStatus { get; set; }

    public DateTime CreatedAt { get; set; }
}
