using AutoParts.Api.Common.Storage;
using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Common.Storage;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace AutoParts.Api.Services.Storage;

public class ImageOptimizationService : IImageOptimizationService
{
    private readonly FileStorageOptions _options;
    private readonly IBusinessLocalizer _localizer;
    private readonly ILogger<ImageOptimizationService> _logger;

    public ImageOptimizationService(
        IOptions<FileStorageOptions> options,
        IBusinessLocalizer localizer,
        ILogger<ImageOptimizationService> logger)
    {
        _options = options.Value;
        _localizer = localizer;
        _logger = logger;
    }

    public async Task<ServiceResult<ImageOptimizationResult>> OptimizeAsync(
        FileUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        var contentType = FileUploadValidationHelper.NormalizeContentType(request.ContentType);
        var extension = FileUploadValidationHelper.GetExtension(contentType);

        if (!_options.ImageOptimization.Enabled ||
            !FileUploadValidationHelper.IsImageContentType(contentType) ||
            contentType.Equals("image/gif", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceResult<ImageOptimizationResult>.Success(
                await CopyOriginalAsync(request, contentType, extension, cancellationToken));
        }

        try
        {
            ResetPosition(request.Content);

            using var image = await Image.LoadAsync(request.Content, cancellationToken);

            var maxWidth = Math.Max(1, _options.ImageOptimization.MaxWidth);
            var maxHeight = Math.Max(1, _options.ImageOptimization.MaxHeight);
            if (image.Width > maxWidth || image.Height > maxHeight)
            {
                image.Mutate(context => context.Resize(new ResizeOptions
                {
                    Size = new Size(maxWidth, maxHeight),
                    Mode = ResizeMode.Max
                }));
            }

            var output = new MemoryStream();
            var resultContentType = contentType;
            var resultExtension = extension;

            if (_options.ImageOptimization.ConvertToWebp)
            {
                resultContentType = "image/webp";
                resultExtension = ".webp";
                await image.SaveAsync(
                    output,
                    new WebpEncoder { Quality = ClampQuality(_options.ImageOptimization.WebpQuality) },
                    cancellationToken);
            }
            else if (contentType.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase))
            {
                await image.SaveAsync(
                    output,
                    new JpegEncoder { Quality = ClampQuality(_options.ImageOptimization.JpegQuality) },
                    cancellationToken);
            }
            else if (contentType.Equals("image/png", StringComparison.OrdinalIgnoreCase))
            {
                await image.SaveAsync(output, new PngEncoder(), cancellationToken);
            }
            else if (contentType.Equals("image/webp", StringComparison.OrdinalIgnoreCase))
            {
                await image.SaveAsync(
                    output,
                    new WebpEncoder { Quality = ClampQuality(_options.ImageOptimization.WebpQuality) },
                    cancellationToken);
            }

            output.Position = 0;
            return ServiceResult<ImageOptimizationResult>.Success(new ImageOptimizationResult
            {
                Content = output,
                ContentType = resultContentType,
                Extension = resultExtension,
                SizeBytes = output.Length
            });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Image optimization failed for content type {ContentType}.", contentType);
            return ServiceResult<ImageOptimizationResult>.Failure(_localizer["Files.ImageOptimizationFailed"]);
        }
    }

    private static async Task<ImageOptimizationResult> CopyOriginalAsync(
        FileUploadRequest request,
        string contentType,
        string extension,
        CancellationToken cancellationToken)
    {
        ResetPosition(request.Content);

        var output = new MemoryStream();
        await request.Content.CopyToAsync(output, cancellationToken);
        output.Position = 0;

        return new ImageOptimizationResult
        {
            Content = output,
            ContentType = contentType,
            Extension = extension,
            SizeBytes = output.Length
        };
    }

    private static void ResetPosition(Stream stream)
    {
        if (stream.CanSeek)
            stream.Position = 0;
    }

    private static int ClampQuality(int quality)
    {
        return Math.Clamp(quality, 1, 100);
    }
}
