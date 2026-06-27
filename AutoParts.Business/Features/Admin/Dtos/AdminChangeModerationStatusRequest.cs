namespace AutoParts.Business.Features.Admin.Dtos;

public class AdminChangeModerationStatusRequest
{
    public int AdminUserId { get; set; }
    public string NewStatusCode { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? Note { get; set; }
}
