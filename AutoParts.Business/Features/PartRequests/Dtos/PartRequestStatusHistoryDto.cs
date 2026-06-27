namespace AutoParts.Business.Features.PartRequests.Dtos;

public class PartRequestStatusHistoryDto
{
    public int Id { get; set; }
    public int PartRequestId { get; set; }
    public string? OldStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public int? ChangedByUserId { get; set; }
    public DateTime ChangedAt { get; set; }
}
