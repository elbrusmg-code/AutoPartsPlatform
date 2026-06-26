using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Vehicle;

public class CarModel : SoftDeleteEntity
{
    public int BrandId { get; set; }
    public Brand Brand { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;

    // Example: BMW 3 Series, Mercedes-Benz E-Class
    public string? DisplayName { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<CarGeneration> Generations { get; set; } = new List<CarGeneration>();
    public ICollection<BodyCode> BodyCodes { get; set; } = new List<BodyCode>();
    public ICollection<EngineCode> EngineCodes { get; set; } = new List<EngineCode>();
}
