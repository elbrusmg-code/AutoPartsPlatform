using AutoParts.Api.Common.Storage;
using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Common.Storage;
using Microsoft.Extensions.Options;

namespace AutoParts.Api.Services.Storage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly FileStorageOptions _options;
    private readonly IWebHostEnvironment _environment;
    private readonly IImageOptimizationService _imageOptimizationService;
    private readonly IBusinessLocalizer _localizer;
    private readonly ILogger<LocalFileStorageService> _logger;

    public LocalFileStorageService(
        IOptions<FileStorageOptions> options,
        IWebHostEnvironment environment,
        IImageOptimizationService imageOptimizationService,
        IBusinessLocalizer localizer,
        ILogger<LocalFileStorageService> logger)
    {
        _options = options.Value;
        _environment = environment;
        _imageOptimizationService = imageOptimizationService;
        _localizer = localizer;
        _logger = logger;
    }

    public async Task<ServiceResult<FileUploadResultDto>> UploadAsync(
        FileUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateRequestAsync(request, cancellationToken);
        if (!validation.Succeeded)
            return ServiceResult<FileUploadResultDto>.Failure(validation.Error!);

        try
        {
            var contentResult = await PrepareContentAsync(request, validation.Upload, cancellationToken);
            if (!contentResult.Succeeded)
                return ServiceResult<FileUploadResultDto>.Failure(contentResult.Errors);

            return ServiceResult<FileUploadResultDto>.Success(
                await SaveAsync(request, validation.Upload, contentResult.Data!, cancellationToken),
                _localizer["Files.Uploaded"]);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "File upload failed for scope {Scope}.", request.Scope);
            return ServiceResult<FileUploadResultDto>.Failure(_localizer["Files.UploadFailed"]);
        }
    }

    public async Task<ServiceResult<List<FileUploadResultDto>>> UploadManyAsync(
        IReadOnlyCollection<FileUploadRequest> requests,
        CancellationToken cancellationToken = default)
    {
        if (requests is null || requests.Count == 0)
            return ServiceResult<List<FileUploadResultDto>>.Failure(_localizer["Files.FileRequired"]);

        var requestList = requests.ToList();
        var uploads = new List<ValidatedFileUpload>(requests.Count);
        foreach (var request in requestList)
        {
            var validation = await ValidateRequestAsync(request, cancellationToken);
            if (!validation.Succeeded)
                return ServiceResult<List<FileUploadResultDto>>.Failure(validation.Error!);

            uploads.Add(validation.Upload);
        }

        try
        {
            var results = new List<FileUploadResultDto>(requestList.Count);
            for (var index = 0; index < requestList.Count; index++)
            {
                var contentResult = await PrepareContentAsync(
                    requestList[index],
                    uploads[index],
                    cancellationToken);

                if (!contentResult.Succeeded)
                    return ServiceResult<List<FileUploadResultDto>>.Failure(contentResult.Errors);

                results.Add(await SaveAsync(
                    requestList[index],
                    uploads[index],
                    contentResult.Data!,
                    cancellationToken));
            }

            return ServiceResult<List<FileUploadResultDto>>.Success(
                results,
                _localizer["Files.UploadedMany"]);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Multiple file upload failed.");
            return ServiceResult<List<FileUploadResultDto>>.Failure(_localizer["Files.UploadFailed"]);
        }
    }

    private Task<FileUploadValidationResult> ValidateRequestAsync(
        FileUploadRequest? request,
        CancellationToken cancellationToken)
    {
        return FileUploadValidationHelper.ValidateAsync(request, _options, _localizer, cancellationToken);
    }

    private Task<ServiceResult<ImageOptimizationResult>> PrepareContentAsync(
        FileUploadRequest request,
        ValidatedFileUpload upload,
        CancellationToken cancellationToken)
    {
        if (_options.ImageOptimization.Enabled && upload.IsImage)
            return _imageOptimizationService.OptimizeAsync(request, cancellationToken);

        ResetPosition(request.Content);

        return Task.FromResult(ServiceResult<ImageOptimizationResult>.Success(new ImageOptimizationResult
        {
            Content = request.Content,
            ContentType = upload.ContentType,
            Extension = upload.Extension,
            SizeBytes = request.SizeBytes
        }));
    }

    private async Task<FileUploadResultDto> SaveAsync(
        FileUploadRequest request,
        ValidatedFileUpload upload,
        ImageOptimizationResult content,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var fileName = FileUploadValidationHelper.GenerateSafeFileName(now, content.Extension);
        var relativeDirectory = Path.Combine(upload.Scope, now.Year.ToString("0000"), now.Month.ToString("00"));
        var rootPath = ResolveRootPath();
        var targetDirectory = Path.Combine(rootPath, relativeDirectory);

        Directory.CreateDirectory(targetDirectory);

        var targetPath = Path.Combine(targetDirectory, fileName);
        await using (var output = new FileStream(
            targetPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true))
        {
            ResetPosition(content.Content);
            await content.Content.CopyToAsync(output, cancellationToken);
        }

        var publicUrl = CombinePublicPath(
            _options.PublicBasePath,
            upload.Scope,
            now.Year.ToString("0000"),
            now.Month.ToString("00"),
            fileName);

        return new FileUploadResultDto
        {
            Url = publicUrl,
            FileName = fileName,
            OriginalFileName = Path.GetFileName(request.OriginalFileName),
            ContentType = content.ContentType,
            SizeBytes = content.SizeBytes,
            Scope = upload.Scope
        };
    }

    private string ResolveRootPath()
    {
        var configuredRoot = string.IsNullOrWhiteSpace(_options.RootPath)
            ? "uploads"
            : _options.RootPath.Trim().TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        var contentRoot = Path.GetFullPath(_environment.ContentRootPath);
        var rootPath = Path.GetFullPath(Path.Combine(contentRoot, configuredRoot));

        if (!rootPath.StartsWith(contentRoot, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Configured upload root path is outside the content root.");

        return rootPath;
    }

    private static string CombinePublicPath(params string[] parts)
    {
        return "/" + string.Join(
            '/',
            parts
                .Where(part => !string.IsNullOrWhiteSpace(part))
                .Select(part => part.Trim('/')));
    }

    private static void ResetPosition(Stream stream)
    {
        if (stream.CanSeek)
            stream.Position = 0;
    }
}
