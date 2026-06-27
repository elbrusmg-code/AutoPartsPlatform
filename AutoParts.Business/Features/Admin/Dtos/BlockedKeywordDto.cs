namespace AutoParts.Business.Features.Admin.Dtos;

public class BlockedKeywordDto
{
    public int Id { get; set; }
    public string Keyword { get; set; } = string.Empty;
    public string? ScopeCode { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
