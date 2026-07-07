namespace AutoParts.Business.Features.Catalog.Dtos;

public class CarModelDto
{
    public int Id { get; set; }
    public int BrandId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? DisplayName { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}
