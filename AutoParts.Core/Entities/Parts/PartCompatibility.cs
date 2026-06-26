using AutoParts.Core.Common;
using AutoParts.Core.Entities.Vehicle;

namespace AutoParts.Core.Entities.Parts;

public class PartCompatibility : SoftDeleteEntity
{
    public int? PartCategoryId { get; set; }
    public PartCategory? PartCategory { get; set; }

    public int? PartSubCategoryId { get; set; }
    public PartSubCategory? PartSubCategory { get; set; }

    public int BrandId { get; set; }
    public Brand Brand { get; set; } = null!;

    public int? CarModelId { get; set; }
    public CarModel? CarModel { get; set; }

    public int? CarGenerationId { get; set; }
    public CarGeneration? CarGeneration { get; set; }

    public int? BodyCodeId { get; set; }
    public BodyCode? BodyCode { get; set; }

    public int? EngineCodeId { get; set; }
    public EngineCode? EngineCode { get; set; }

    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;
}
