namespace AutoParts.Business.Features.Admin.Dtos;

public class ChangeReportStatusRequest
{
    public int AdminUserId { get; set; }
    public string NewStatusCode { get; set; } = string.Empty;
    public string? Note { get; set; }
}
