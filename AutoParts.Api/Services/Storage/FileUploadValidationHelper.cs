using AutoParts.Api.Common.Storage;
using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Storage;

namespace AutoParts.Api.Services.Storage;

internal static class FileUploadValidationHelper
{
    private const int HeaderByteCount = 12;

    private static readonly HashSet<string> AllowedScopes = new(StringComparer.OrdinalIgnoreCase)
    {
        "listing-images",
        "seller-logos",
        "seller-covers",
        "part-request-images",
        "seller-offer-images",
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

    public static async Task<FileUploadValidationResult> ValidateAsync(
        FileUploadRequest? request,
        FileStorageOptions options,
        IBusinessLocalizer localizer,
        CancellationToken cancellationToken = default)
    {
        if (request is null ||
            request.Content is null ||
            request.Content == Stream.Null ||
            request.SizeBytes <= 0)
        {
            return FileUploadValidationResult.Failure(localizer["Files.FileRequired"]);
        }

        var scope = NormalizeScope(request.Scope);
        if (!AllowedScopes.Contains(scope))
            return FileUploadValidationResult.Failure(localizer["Files.InvalidScope"]);

        var contentType = NormalizeContentType(request.ContentType);
        if (!IsAllowedContentType(scope, contentType))
            return FileUploadValidationResult.Failure(localizer["Files.InvalidType"]);

        var maxSize = scope.Equals("message-attachments", StringComparison.OrdinalIgnoreCase)
            ? options.MaxFileSizeBytes
            : options.MaxImageSizeBytes;

        if (request.SizeBytes > maxSize)
            return FileUploadValidationResult.Failure(localizer["Files.TooLarge"]);

        var header = await ReadHeaderAsync(request, cancellationToken);
        if (!IsValidSignature(contentType, header))
            return FileUploadValidationResult.Failure(GetInvalidContentMessage(contentType, localizer));

        return FileUploadValidationResult.Success(
            new ValidatedFileUpload(
                scope,
                contentType,
                GetExtension(contentType),
                IsImageContentType(contentType)));
    }

    public static string GenerateSafeFileName(DateTime timestamp, string extension)
    {
        return $"{timestamp:yyyyMMddHHmmss}_{Guid.NewGuid():N}{extension}";
    }

    public static bool IsImageContentType(string contentType)
    {
        return AllowedImageContentTypes.Contains(NormalizeContentType(contentType));
    }

    public static string GetExtension(string contentType)
    {
        return NormalizeContentType(contentType) switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            "image/gif" => ".gif",
            "application/pdf" => ".pdf",
            _ => throw new InvalidOperationException("Unsupported content type.")
        };
    }

    private static string NormalizeScope(string? scope)
    {
        return string.IsNullOrWhiteSpace(scope)
            ? string.Empty
            : scope.Trim().ToLowerInvariant();
    }

    public static string NormalizeContentType(string? contentType)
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

    private static async Task<byte[]> ReadHeaderAsync(
        FileUploadRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Content.CanSeek)
        {
            request.Content.Position = 0;
            var header = await ReadBytesAsync(request.Content, HeaderByteCount, cancellationToken);
            request.Content.Position = 0;
            return header;
        }

        var copy = new MemoryStream((int)Math.Min(request.SizeBytes, int.MaxValue));
        await request.Content.CopyToAsync(copy, cancellationToken);
        copy.Position = 0;
        request.Content = copy;

        var copiedHeader = await ReadBytesAsync(copy, HeaderByteCount, cancellationToken);
        copy.Position = 0;
        return copiedHeader;
    }

    private static async Task<byte[]> ReadBytesAsync(
        Stream stream,
        int count,
        CancellationToken cancellationToken)
    {
        var buffer = new byte[count];
        var totalRead = 0;

        while (totalRead < count)
        {
            var read = await stream.ReadAsync(
                buffer.AsMemory(totalRead, count - totalRead),
                cancellationToken);

            if (read == 0)
                break;

            totalRead += read;
        }

        return totalRead == buffer.Length
            ? buffer
            : buffer[..totalRead];
    }

    private static bool IsValidSignature(string contentType, byte[] header)
    {
        return contentType switch
        {
            "image/jpeg" => IsJpeg(header),
            "image/png" => IsPng(header),
            "image/webp" => IsWebp(header),
            "image/gif" => IsGif(header),
            "application/pdf" => IsPdf(header),
            _ => false
        };
    }

    private static bool IsJpeg(byte[] header)
    {
        return header.Length >= 3 &&
            header[0] == 0xFF &&
            header[1] == 0xD8 &&
            header[2] == 0xFF;
    }

    private static bool IsPng(byte[] header)
    {
        return header.Length >= 8 &&
            header[0] == 0x89 &&
            header[1] == 0x50 &&
            header[2] == 0x4E &&
            header[3] == 0x47 &&
            header[4] == 0x0D &&
            header[5] == 0x0A &&
            header[6] == 0x1A &&
            header[7] == 0x0A;
    }

    private static bool IsWebp(byte[] header)
    {
        return header.Length >= 12 &&
            header[0] == 0x52 &&
            header[1] == 0x49 &&
            header[2] == 0x46 &&
            header[3] == 0x46 &&
            header[8] == 0x57 &&
            header[9] == 0x45 &&
            header[10] == 0x42 &&
            header[11] == 0x50;
    }

    private static bool IsGif(byte[] header)
    {
        return header.Length >= 6 &&
            header[0] == 0x47 &&
            header[1] == 0x49 &&
            header[2] == 0x46 &&
            header[3] == 0x38 &&
            (header[4] == 0x37 || header[4] == 0x39) &&
            header[5] == 0x61;
    }

    private static bool IsPdf(byte[] header)
    {
        return header.Length >= 5 &&
            header[0] == 0x25 &&
            header[1] == 0x50 &&
            header[2] == 0x44 &&
            header[3] == 0x46 &&
            header[4] == 0x2D;
    }

    private static string GetInvalidContentMessage(string contentType, IBusinessLocalizer localizer)
    {
        if (IsImageContentType(contentType))
            return localizer["Files.InvalidImageContent"];

        return contentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase)
            ? localizer["Files.InvalidPdfContent"]
            : localizer["Files.InvalidContent"];
    }
}

internal class FileUploadValidationResult
{
    public bool Succeeded { get; init; }
    public string? Error { get; init; }
    public ValidatedFileUpload Upload { get; init; }

    public static FileUploadValidationResult Success(ValidatedFileUpload upload)
    {
        return new FileUploadValidationResult
        {
            Succeeded = true,
            Upload = upload
        };
    }

    public static FileUploadValidationResult Failure(string error)
    {
        return new FileUploadValidationResult
        {
            Succeeded = false,
            Error = error
        };
    }
}

internal readonly record struct ValidatedFileUpload(
    string Scope,
    string ContentType,
    string Extension,
    bool IsImage);
