using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Vehicle;

public class BodyCode : SoftDeleteEntity
{
    public int CarModelId { get; set; }
    public CarModel CarModel { get; set; } = null!;

    public int? CarGenerationId { get; set; }
    public CarGeneration? CarGeneration { get; set; }

    // Example: F30, F10, E60, W211, W212
    public string Code { get; set; } = null!;

    // Example: Sedan, Touring, Coupe. Keep as string for now, not enum.
    public string? BodyTypeName { get; set; }

    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
