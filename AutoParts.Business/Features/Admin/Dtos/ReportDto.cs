namespace AutoParts.Business.Features.Admin.Dtos;

public class ReportDto
{
    public int Id { get; set; }
    public int? ReporterUserId { get; set; }
    public string? TargetType { get; set; }
    public int? TargetId { get; set; }
    public string? ReasonName { get; set; }
    public string? Description { get; set; }
    public string? StatusCode { get; set; }
    public string? ReporterName { get; set; }
    public string? ReporterEmail { get; set; }
    public string? ReporterPhoneNumber { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
