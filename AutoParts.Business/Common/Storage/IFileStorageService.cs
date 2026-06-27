using AutoParts.Business.Common.Models;

namespace AutoParts.Business.Common.Storage;

public interface IFileStorageService
{
    Task<ServiceResult<FileUploadResultDto>> UploadAsync(
        FileUploadRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<FileUploadResultDto>>> UploadManyAsync(
        IReadOnlyCollection<FileUploadRequest> requests,
        CancellationToken cancellationToken = default);
}
