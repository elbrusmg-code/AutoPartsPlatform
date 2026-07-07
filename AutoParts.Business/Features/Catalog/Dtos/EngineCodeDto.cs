namespace AutoParts.Business.Features.Catalog.Dtos;

public class EngineCodeDto
{
    public int Id { get; set; }
    public int CarModelId { get; set; }
    public int? CarGenerationId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? FuelTypeName { get; set; }
    public decimal? Displacement { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}
