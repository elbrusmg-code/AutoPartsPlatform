namespace AutoParts.Business.Features.Catalog.Dtos;

public class PartCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public int DisplayOrder { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}
