using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Monetization.Dtos;

namespace AutoParts.Business.Features.Monetization.Interfaces;

public interface IAutoBumpService
{
    Task<ServiceResult<AutoBumpSubscriptionDto>> ActivateAsync(ActivateAutoBumpRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AutoBumpSubscriptionDto>> ChangeStatusAsync(int id, string action, AutoBumpActionRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<List<AutoBumpSubscriptionDto>>> GetAdminSubscriptionsAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<List<AutoBumpWorkerRunDto>>> GetWorkerRunsAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<List<AutoBumpSubscriptionDto>>> GetMineAsync(int userId, CancellationToken cancellationToken = default);
    Task<AutoBumpRunResultDto> RunDueAsync(CancellationToken cancellationToken = default);
}
