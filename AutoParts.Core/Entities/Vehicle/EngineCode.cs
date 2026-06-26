using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Vehicle;

public class EngineCode : SoftDeleteEntity
{
    public int CarModelId { get; set; }
    public CarModel CarModel { get; set; } = null!;

    public int? CarGenerationId { get; set; }
    public CarGeneration? CarGeneration { get; set; }

    // Example: N47, B48, OM646, M271
    public string Code { get; set; } = null!;

    public string? Name { get; set; }

    // Example: Diesel, Petrol, Hybrid. Keep as string for now, not enum.
    public string? FuelTypeName { get; set; }

    public string? Displacement { get; set; }

    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }

    public bool IsActive { get; set; } = true;
}
