namespace AutoParts.Business.Features.Catalog.Dtos;

public class PartSubCategoryDto
{
    public int Id { get; set; }
    public int PartCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}
