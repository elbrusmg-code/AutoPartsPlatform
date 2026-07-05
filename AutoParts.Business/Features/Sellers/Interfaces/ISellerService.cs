using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Sellers.Dtos;

namespace AutoParts.Business.Features.Sellers.Interfaces;

public interface ISellerService
{
    Task<ServiceResult<List<SellerProfileCardDto>>> GetLatestAsync(
        int take = 12,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SellerProfileDetailDto>> GetDetailAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SellerProfileDetailDto>> GetDetailBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SellerProfileDetailDto>> GetByUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<IndividualSellerPublicDto>> GetIndividualSellerPublicAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SellerProfileMutationResultDto>> CreateAsync(
        CreateSellerProfileRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SellerProfileMutationResultDto>> UpdateAsync(
        int id,
        UpdateSellerProfileRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> DeleteAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<SellerBranchDto>>> GetBranchesAsync(
        int sellerProfileId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SellerBranchMutationResultDto>> CreateBranchAsync(
        CreateSellerBranchRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SellerBranchMutationResultDto>> UpdateBranchAsync(
        int branchId,
        UpdateSellerBranchRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> DeleteBranchAsync(
        int branchId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<SellerWorkingHourDto>>> GetWorkingHoursAsync(
        int sellerProfileId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<SellerWorkingHourDto>>> UpdateWorkingHoursAsync(
        UpdateSellerWorkingHoursRequest request,
        CancellationToken cancellationToken = default);
}
