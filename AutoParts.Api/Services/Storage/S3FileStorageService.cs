using Amazon.S3;
using Amazon.S3.Model;
using AutoParts.Api.Common.Storage;
using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Common.Storage;
using Microsoft.Extensions.Options;

namespace AutoParts.Api.Services.Storage;

public class S3FileStorageService : IFileStorageService
{
    private readonly FileStorageOptions _options;
    private readonly IImageOptimizationService _imageOptimizationService;
    private readonly IBusinessLocalizer _localizer;
    private readonly ILogger<S3FileStorageService> _logger;

    public S3FileStorageService(
        IOptions<FileStorageOptions> options,
        IImageOptimizationService imageOptimizationService,
        IBusinessLocalizer localizer,
        ILogger<S3FileStorageService> logger)
    {
        _options = options.Value;
        _imageOptimizationService = imageOptimizationService;
        _localizer = localizer;
        _logger = logger;
    }

    public async Task<ServiceResult<FileUploadResultDto>> UploadAsync(
        FileUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await FileUploadValidationHelper.ValidateAsync(
            request,
            _options,
            _localizer,
            cancellationToken);

        if (!validation.Succeeded)
            return ServiceResult<FileUploadResultDto>.Failure(validation.Error!);

        if (!HasRequiredConfiguration())
            return ServiceResult<FileUploadResultDto>.Failure(_localizer["Files.UploadFailed"]);

        try
        {
            var contentResult = await PrepareContentAsync(request, validation.Upload, cancellationToken);
            if (!contentResult.Succeeded)
                return ServiceResult<FileUploadResultDto>.Failure(contentResult.Errors);

            return ServiceResult<FileUploadResultDto>.Success(
                await UploadObjectAsync(request, validation.Upload, contentResult.Data!, cancellationToken),
                _localizer["Files.Uploaded"]);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "S3-compatible file upload failed for scope {Scope}.", validation.Upload.Scope);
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
        var uploads = new List<ValidatedFileUpload>(requestList.Count);
        foreach (var request in requestList)
        {
            var validation = await FileUploadValidationHelper.ValidateAsync(
                request,
                _options,
                _localizer,
                cancellationToken);

            if (!validation.Succeeded)
                return ServiceResult<List<FileUploadResultDto>>.Failure(validation.Error!);

            uploads.Add(validation.Upload);
        }

        if (!HasRequiredConfiguration())
            return ServiceResult<List<FileUploadResultDto>>.Failure(_localizer["Files.UploadFailed"]);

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

                results.Add(await UploadObjectAsync(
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
            _logger.LogError(exception, "Multiple S3-compatible file upload failed.");
            return ServiceResult<List<FileUploadResultDto>>.Failure(_localizer["Files.UploadFailed"]);
        }
    }

    private async Task<FileUploadResultDto> UploadObjectAsync(
        FileUploadRequest request,
        ValidatedFileUpload upload,
        ImageOptimizationResult content,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var fileName = FileUploadValidationHelper.GenerateSafeFileName(now, content.Extension);
        var objectKey = string.Join(
            '/',
            upload.Scope,
            now.Year.ToString("0000"),
            now.Month.ToString("00"),
            fileName);

        using var client = CreateClient();

        var putRequest = new PutObjectRequest
        {
            BucketName = _options.S3.BucketName,
            Key = objectKey,
            InputStream = content.Content,
            ContentType = content.ContentType
        };

        ResetPosition(content.Content);
        await client.PutObjectAsync(putRequest, cancellationToken);

        return new FileUploadResultDto
        {
            Url = BuildPublicUrl(objectKey),
            FileName = fileName,
            OriginalFileName = Path.GetFileName(request.OriginalFileName),
            ContentType = content.ContentType,
            SizeBytes = content.SizeBytes,
            Scope = upload.Scope
        };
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

    private IAmazonS3 CreateClient()
    {
        var config = new AmazonS3Config
        {
            ServiceURL = _options.S3.ServiceUrl,
            ForcePathStyle = _options.S3.ForcePathStyle,
            AuthenticationRegion = string.IsNullOrWhiteSpace(_options.S3.Region)
                ? "auto"
                : _options.S3.Region.Trim()
        };

        return new AmazonS3Client(
            _options.S3.AccessKey,
            _options.S3.SecretKey,
            config);
    }

    private bool HasRequiredConfiguration()
    {
        var missingFields = GetMissingRequiredConfigurationFields();
        var hasConfiguration = missingFields.Count == 0;

        if (!hasConfiguration)
        {
            _logger.LogWarning(
                "S3-compatible file storage is selected but required configuration is missing: {MissingFields}.",
                string.Join(", ", missingFields));
        }

        return hasConfiguration;
    }

    private List<string> GetMissingRequiredConfigurationFields()
    {
        var missingFields = new List<string>();

        if (string.IsNullOrWhiteSpace(_options.S3.ServiceUrl))
            missingFields.Add("FileStorage:S3:ServiceUrl");

        if (string.IsNullOrWhiteSpace(_options.S3.BucketName))
            missingFields.Add("FileStorage:S3:BucketName");

        if (string.IsNullOrWhiteSpace(_options.S3.AccessKey))
            missingFields.Add("FileStorage:S3:AccessKey");

        if (string.IsNullOrWhiteSpace(_options.S3.SecretKey))
            missingFields.Add("FileStorage:S3:SecretKey");

        return missingFields;
    }

    private string BuildPublicUrl(string objectKey)
    {
        return string.IsNullOrWhiteSpace(_options.S3.PublicBaseUrl)
            ? objectKey
            : $"{_options.S3.PublicBaseUrl.TrimEnd('/')}/{objectKey}";
    }

    private static void ResetPosition(Stream stream)
    {
        if (stream.CanSeek)
            stream.Position = 0;
    }
}
