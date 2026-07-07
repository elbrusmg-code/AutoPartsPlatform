namespace AutoParts.Business.Features.Catalog.Dtos;

public class CarGenerationDto
{
    public int Id { get; set; }
    public int CarModelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? MainCode { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}
