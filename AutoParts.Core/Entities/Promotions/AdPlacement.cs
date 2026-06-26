using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Promotions;

public class AdPlacement : SoftDeleteEntity
{
    // Example: home_top, listing_detail_sidebar, category_top, mobile_home_banner
    public string Code { get; set; } = null!;

    // Default display name. Later translations can be added.
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    // web, mobile, both. Keep as string for now, not enum.
    public string Platform { get; set; } = "web";

    public int? Width { get; set; }
    public int? Height { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<AdCampaign> Campaigns { get; set; } = new List<AdCampaign>();
}
