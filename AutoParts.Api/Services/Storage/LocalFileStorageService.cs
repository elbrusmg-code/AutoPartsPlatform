using AutoParts.Api.Common.Storage;
using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Common.Storage;
using Microsoft.Extensions.Options;

namespace AutoParts.Api.Services.Storage;

public class LocalFileStorageService : IFileStorageService
{
    private static readonly HashSet<string> AllowedScopes = new(StringComparer.OrdinalIgnoreCase)
    {
        "listing-images",
        "seller-logos",
        "seller-covers",
        "part-request-images",
        "message-attachments",
        "admin-content"
    };

    private static readonly HashSet<string> AllowedImageContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/gif"
    };

    private static readonly HashSet<string> AllowedMessageAttachmentContentTypes =
        new(AllowedImageContentTypes, StringComparer.OrdinalIgnoreCase)
        {
            "application/pdf"
        };

    private readonly FileStorageOptions _options;
    private readonly IWebHostEnvironment _environment;
    private readonly IBusinessLocalizer _localizer;
    private readonly ILogger<LocalFileStorageService> _logger;

    public LocalFileStorageService(
        IOptions<FileStorageOptions> options,
        IWebHostEnvironment environment,
        IBusinessLocalizer localizer,
        ILogger<LocalFileStorageService> logger)
    {
        _options = options.Value;
        _environment = environment;
        _localizer = localizer;
        _logger = logger;
    }

    public async Task<ServiceResult<FileUploadResultDto>> UploadAsync(
        FileUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidateRequest(request);
        if (validationError is not null)
            return ServiceResult<FileUploadResultDto>.Failure(validationError);

        try
        {
            return ServiceResult<FileUploadResultDto>.Success(
                await SaveAsync(request, cancellationToken),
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
        if (requests.Count == 0)
            return ServiceResult<List<FileUploadResultDto>>.Failure(_localizer["Files.FileRequired"]);

        foreach (var request in requests)
        {
            var validationError = ValidateRequest(request);
            if (validationError is not null)
                return ServiceResult<List<FileUploadResultDto>>.Failure(validationError);
        }

        try
        {
            var results = new List<FileUploadResultDto>();
            foreach (var request in requests)
            {
                results.Add(await SaveAsync(request, cancellationToken));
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

    private string? ValidateRequest(FileUploadRequest? request)
    {
        if (request is null ||
            request.Content is null ||
            request.Content == Stream.Null ||
            request.SizeBytes <= 0)
        {
            return _localizer["Files.FileRequired"];
        }

        var scope = NormalizeScope(request.Scope);
        if (!AllowedScopes.Contains(scope))
            return _localizer["Files.InvalidScope"];

        var contentType = NormalizeContentType(request.ContentType);
        if (!IsAllowedContentType(scope, contentType))
            return _localizer["Files.InvalidType"];

        var maxSize = scope.Equals("message-attachments", StringComparison.OrdinalIgnoreCase)
            ? _options.MaxFileSizeBytes
            : _options.MaxImageSizeBytes;

        return request.SizeBytes > maxSize
            ? _localizer["Files.TooLarge"]
            : null;
    }

    private async Task<FileUploadResultDto> SaveAsync(
        FileUploadRequest request,
        CancellationToken cancellationToken)
    {
        var scope = NormalizeScope(request.Scope);
        var contentType = NormalizeContentType(request.ContentType);
        var extension = GetExtension(contentType);
        var now = DateTime.UtcNow;
        var fileName = $"{now:yyyyMMddHHmmss}_{Guid.NewGuid():N}{extension}";
        var relativeDirectory = Path.Combine(scope, now.Year.ToString("0000"), now.Month.ToString("00"));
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
            await request.Content.CopyToAsync(output, cancellationToken);
        }

        var publicUrl = CombinePublicPath(
            _options.PublicBasePath,
            scope,
            now.Year.ToString("0000"),
            now.Month.ToString("00"),
            fileName);

        return new FileUploadResultDto
        {
            Url = publicUrl,
            FileName = fileName,
            OriginalFileName = Path.GetFileName(request.OriginalFileName),
            ContentType = contentType,
            SizeBytes = request.SizeBytes,
            Scope = scope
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

    private static string NormalizeScope(string? scope)
    {
        return string.IsNullOrWhiteSpace(scope)
            ? string.Empty
            : scope.Trim().ToLowerInvariant();
    }

    private static string NormalizeContentType(string? contentType)
    {
        return string.IsNullOrWhiteSpace(contentType)
            ? string.Empty
            : contentType.Split(';', StringSplitOptions.RemoveEmptyEntries)[0].Trim().ToLowerInvariant();
    }

    private static bool IsAllowedContentType(string scope, string contentType)
    {
        return scope.Equals("message-attachments", StringComparison.OrdinalIgnoreCase)
            ? AllowedMessageAttachmentContentTypes.Contains(contentType)
            : AllowedImageContentTypes.Contains(contentType);
    }

    private static string GetExtension(string contentType)
    {
        return contentType switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            "image/gif" => ".gif",
            "application/pdf" => ".pdf",
            _ => throw new InvalidOperationException("Unsupported content type.")
        };
    }

    private static string CombinePublicPath(params string[] parts)
    {
        return "/" + string.Join(
            '/',
            parts
                .Where(part => !string.IsNullOrWhiteSpace(part))
                .Select(part => part.Trim('/')));
    }
}
