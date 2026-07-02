using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Common.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/uploads")]
public class UploadsController : ControllerBase
{
    private readonly IFileStorageService _fileStorageService;

    public UploadsController(IFileStorageService fileStorageService)
    {
        _fileStorageService = fileStorageService;
    }

    [HttpPost("{scope}/single")]
    [RequestSizeLimit(104_857_600)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadSingle(
        string scope,
        [FromForm] IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (!IsUploadAllowed(scope))
            return Unauthorized();

        if (file is null)
        {
            var missingResult = await _fileStorageService.UploadAsync(
                new FileUploadRequest { Scope = scope },
                cancellationToken);

            return missingResult.ToActionResult(this);
        }

        using var stream = file.OpenReadStream();
        var result = await _fileStorageService.UploadAsync(
            CreateUploadRequest(scope, file, stream),
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("{scope}/many")]
    [RequestSizeLimit(104_857_600)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadMany(
        string scope,
        [FromForm] List<IFormFile>? files,
        CancellationToken cancellationToken)
    {
        if (!IsUploadAllowed(scope))
            return Unauthorized();

        if (files is null || files.Count == 0)
        {
            var missingResult = await _fileStorageService.UploadManyAsync(
                Array.Empty<FileUploadRequest>(),
                cancellationToken);

            return missingResult.ToActionResult(this);
        }

        var streams = new List<Stream>();

        try
        {
            var requests = new List<FileUploadRequest>();
            foreach (var file in files)
            {
                var stream = file.OpenReadStream();
                streams.Add(stream);
                requests.Add(CreateUploadRequest(scope, file, stream));
            }

            var result = await _fileStorageService.UploadManyAsync(
                requests,
                cancellationToken);

            return result.ToActionResult(this);
        }
        finally
        {
            foreach (var stream in streams)
            {
                stream.Dispose();
            }
        }
    }

    private bool IsUploadAllowed(string scope)
    {
        return IsPublicUploadScope(scope) || User.Identity?.IsAuthenticated == true;
    }

    private static bool IsPublicUploadScope(string scope)
    {
        return string.Equals(scope, "listing-images", StringComparison.OrdinalIgnoreCase)
            || string.Equals(scope, "part-request-images", StringComparison.OrdinalIgnoreCase);
    }

    private static FileUploadRequest CreateUploadRequest(
        string scope,
        IFormFile file,
        Stream stream)
    {
        return new FileUploadRequest
        {
            Content = stream,
            OriginalFileName = file.FileName,
            ContentType = file.ContentType,
            SizeBytes = file.Length,
            Scope = scope
        };
    }
}
