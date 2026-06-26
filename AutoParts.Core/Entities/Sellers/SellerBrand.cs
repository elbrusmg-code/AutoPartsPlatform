using AutoParts.Core.Common;
using AutoParts.Core.Entities.Vehicle;

namespace AutoParts.Core.Entities.Sellers;

public class SellerBrand : BaseEntity
{
    public int SellerProfileId { get; set; }
    public SellerProfile SellerProfile { get; set; } = null!;

    public int BrandId { get; set; }
    public Brand Brand { get; set; } = null!;
}
