using AutoParts.Core.Enums;

namespace AutoParts.Business.Features.PartRequests.Dtos;

public class ChangePartRequestStatusRequest
{
    public int UserId { get; set; }
    public PartRequestStatus NewStatus { get; set; }
    public string? Reason { get; set; }
}
