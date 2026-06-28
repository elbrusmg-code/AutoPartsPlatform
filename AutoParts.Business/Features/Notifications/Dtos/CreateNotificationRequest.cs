namespace AutoParts.Business.Features.Notifications.Dtos;

public class CreateNotificationRequest
{
    public int UserId { get; set; }
    public string TypeCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Message { get; set; }
    public string? TargetType { get; set; }
    public int? TargetId { get; set; }
    public string? Url { get; set; }
}
