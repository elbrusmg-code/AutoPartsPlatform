using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Vehicle;

public class Brand : SoftDeleteEntity
{
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string? LogoUrl { get; set; }
    public string? CountryName { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<CarModel> Models { get; set; } = new List<CarModel>();
}
