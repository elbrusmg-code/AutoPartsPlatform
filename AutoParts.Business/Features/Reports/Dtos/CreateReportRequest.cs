namespace AutoParts.Business.Features.Reports.Dtos;

public class CreateReportRequest
{
    public string TargetType { get; set; } = string.Empty;
    public int TargetId { get; set; }
    public string ReasonType { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class CreatedReportDto
{
    public int Id { get; set; }
    public string Status { get; set; } = "pending";
}
