namespace AutoParts.Business.Features.Localization.Dtos;

public class StaticContentDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? DefaultTitle { get; set; }
    public string? DefaultBody { get; set; }
    public bool IsActive { get; set; }
}
