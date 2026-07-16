namespace AutoParts.Business.Features.Monetization.Dtos;

public class ChangePromotionPackageStatusRequest
{
    public int AdminUserId { get; set; }
    public bool IsActive { get; set; }
}
