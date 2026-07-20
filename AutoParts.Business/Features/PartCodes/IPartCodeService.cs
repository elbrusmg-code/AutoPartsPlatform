namespace AutoParts.Business.Features.PartCodes;

public interface IPartCodeService
{
    Task<PartCodeLookupDto> LookupAsync(string? code, CancellationToken ct);
    Task<List<PartCodeItemDto>> ListAsync(string? query, CancellationToken ct);
    Task<PartCodeItemDto?> GetAsync(int id, CancellationToken ct);
    Task<PartCodeItemDto> CreateAsync(UpsertPartCodeItemRequest request, int userId, CancellationToken ct);
    Task<PartCodeItemDto?> UpdateAsync(int id, UpsertPartCodeItemRequest request, int userId, CancellationToken ct);
    Task<PartCodeItemDto?> ChangeStatusAsync(int id, ChangePartCodeStatusRequest request, int userId, CancellationToken ct);
    Task<PartCodeAliasDto?> AddAliasAsync(int id, AddPartCodeAliasRequest request, int userId, CancellationToken ct);
    Task<bool> RemoveAliasAsync(int id, int aliasId, int userId, CancellationToken ct);
    Task<PartCodeFitmentDto?> AddFitmentAsync(int id, AddPartCodeFitmentRequest request, int userId, CancellationToken ct);
    Task<bool> RemoveFitmentAsync(int id, int fitmentId, int userId, CancellationToken ct);
}
