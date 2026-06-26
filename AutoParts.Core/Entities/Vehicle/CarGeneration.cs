using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Vehicle;

public class CarGeneration : SoftDeleteEntity
{
    public int CarModelId { get; set; }
    public CarModel CarModel { get; set; } = null!;

    // Example: 5th Generation, F30/F31, W211
    public string Name { get; set; } = null!;

    // Example: F30, W211, E60. This can be empty if generation has multiple body codes.
    public string? MainCode { get; set; }

    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<BodyCode> BodyCodes { get; set; } = new List<BodyCode>();
    public ICollection<EngineCode> EngineCodes { get; set; } = new List<EngineCode>();
}
