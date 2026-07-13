namespace AutoParts.Business.Features.Admin.Dtos;

public class ReportDetailDto : ReportDto
{
    public int? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNote { get; set; }
    public ReportTargetContextDto? TargetContext { get; set; }
    public List<string> StatusHistory { get; set; } = new();
}

public class ReportTargetContextDto
{
    public string TargetType { get; set; } = string.Empty;
    public int TargetId { get; set; }
    public string? Title { get; set; }
    public string? Slug { get; set; }
    public string? Status { get; set; }
    public int? OwnerUserId { get; set; }
    public int? SellerProfileId { get; set; }
    public string? SellerName { get; set; }
    public int? CustomerUserId { get; set; }
    public string? Email { get; set; }
    public string? Name { get; set; }
    public string? AdminPath { get; set; }
    public string? PublicPath { get; set; }
    public bool IsPrivateContentRedacted { get; set; }
    public string? PrivacyNote { get; set; }
}
