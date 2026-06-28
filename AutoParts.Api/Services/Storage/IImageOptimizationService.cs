using AutoParts.Business.Common.Models;
using AutoParts.Business.Common.Storage;

namespace AutoParts.Api.Services.Storage;

public interface IImageOptimizationService
{
    Task<ServiceResult<ImageOptimizationResult>> OptimizeAsync(
        FileUploadRequest request,
        CancellationToken cancellationToken = default);
}
