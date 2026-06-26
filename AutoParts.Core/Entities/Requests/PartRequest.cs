using AutoParts.Core.Common;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Entities.Vehicle;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Requests;

public class PartRequest : SoftDeleteEntity
{
    // Nullable because guests can submit part requests.
    // Later this can reference AppUser.
    public int? UserId { get; set; }

    public string ContactName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string? WhatsAppNumber { get; set; }
    public string? Email { get; set; }

    public int? CityId { get; set; }
    public City? City { get; set; }

    public int? BrandId { get; set; }
    public Brand? Brand { get; set; }

    public int? CarModelId { get; set; }
    public CarModel? CarModel { get; set; }

    public int? CarGenerationId { get; set; }
    public CarGeneration? CarGeneration { get; set; }

    public int? BodyCodeId { get; set; }
    public BodyCode? BodyCode { get; set; }

    public int? EngineCodeId { get; set; }
    public EngineCode? EngineCode { get; set; }

    public int? VehicleYear { get; set; }

    public int? PartCategoryId { get; set; }
    public PartCategory? PartCategory { get; set; }

    public int? PartSubCategoryId { get; set; }
    public PartSubCategory? PartSubCategory { get; set; }

    // User-written part name, for example: "sol fara", "arxa stop", "N47 turbo".
    public string PartName { get; set; } = null!;

    public string? Description { get; set; }

    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }

    // Example: new, used, original, any. Keep as string for now.
    public string? PreferredConditionName { get; set; }

    public decimal? MaxBudget { get; set; }

    public int? CurrencyId { get; set; }
    public Currency? Currency { get; set; }

    public PartRequestStatus Status { get; set; } = PartRequestStatus.Open;

    public DateTime? ExpiresAt { get; set; }

    public bool IsGuestRequest { get; set; }
    public bool AllowWhatsAppContact { get; set; } = true;
    public bool AllowPhoneContact { get; set; } = true;

    public ICollection<PartRequestImage> Images { get; set; } = new List<PartRequestImage>();
    public ICollection<SellerOffer> Offers { get; set; } = new List<SellerOffer>();
    public ICollection<PartRequestStatusHistory> StatusHistories { get; set; } = new List<PartRequestStatusHistory>();
}
