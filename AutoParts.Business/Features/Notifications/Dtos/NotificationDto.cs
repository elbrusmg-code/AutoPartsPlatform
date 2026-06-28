namespace AutoParts.Business.Features.Notifications.Dtos;

public class NotificationDto
{
    public int Id { get; set; }
    public string TypeCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Message { get; set; }
    public string? TargetType { get; set; }
    public int? TargetId { get; set; }
    public string? Url { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
}
