namespace AutoParts.Business.Features.Admin.Dtos.Users;

public class AdminUserMutationResultDto
{
    public int UserId { get; set; }
    public string? Role { get; set; }
    public bool IsActive { get; set; }
    public bool IsBlocked { get; set; }
}
