namespace AutoParts.Business.Features.Admin.Dtos;

public class UpdateBlockedKeywordRequest
{
    public int AdminUserId { get; set; }
    public string Keyword { get; set; } = string.Empty;
    public string? ScopeCode { get; set; }
    public bool IsActive { get; set; } = true;
}
