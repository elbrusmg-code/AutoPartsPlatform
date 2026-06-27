using AutoParts.Core.Enums;

namespace AutoParts.Business.Features.PartRequests.Dtos;

public class ChangeSellerOfferStatusRequest
{
    public int UserId { get; set; }
    public SellerOfferStatus NewStatus { get; set; }
    public string? Reason { get; set; }
}
