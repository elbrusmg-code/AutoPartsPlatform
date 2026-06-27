namespace AutoParts.Business.Features.Admin.Dtos.Users;

public class AdminUpdateUserRoleRequest
{
    public int AdminUserId { get; set; }
    public string RoleCode { get; set; } = string.Empty;
}
