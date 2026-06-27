namespace AutoParts.Business.Features.Admin.Dtos;

public class ReportDetailDto : ReportDto
{
    public List<string> StatusHistory { get; set; } = new();
}
