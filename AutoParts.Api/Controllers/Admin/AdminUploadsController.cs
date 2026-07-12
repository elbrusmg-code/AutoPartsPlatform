using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Admin.Dtos;
using AutoParts.Business.Features.Admin.Interfaces;
using AutoParts.Business.Common.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin/uploads")]
public class AdminUploadsController : ControllerBase
{
    private const string AdminContentScope = "admin-content";

    private readonly IAdminService _adminService;
    private readonly IFileStorageService _fileStorageService;

    public AdminUploadsController(
        IAdminService adminService,
        IFileStorageService fileStorageService)
    {
        _adminService = adminService;
        _fileStorageService = fileStorageService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetInventory(
        [FromQuery] AdminUploadInventoryQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _adminService.GetUploadInventoryAsync(
            query ?? new AdminUploadInventoryQuery(),
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("admin-content/single")]
    [RequestSizeLimit(104_857_600)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadSingle(
        [FromForm] IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null)
        {
            var missingResult = await _fileStorageService.UploadAsync(
                new FileUploadRequest { Scope = AdminContentScope },
                cancellationToken);

            return missingResult.ToActionResult(this);
        }

        using var stream = file.OpenReadStream();
        var result = await _fileStorageService.UploadAsync(
            CreateUploadRequest(file, stream),
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("admin-content/many")]
    [RequestSizeLimit(104_857_600)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadMany(
        [FromForm] List<IFormFile>? files,
        CancellationToken cancellationToken)
    {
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
                requests.Add(CreateUploadRequest(file, stream));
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

    private static FileUploadRequest CreateUploadRequest(
        IFormFile file,
        Stream stream)
    {
        return new FileUploadRequest
        {
            Content = stream,
            OriginalFileName = file.FileName,
            ContentType = file.ContentType,
            SizeBytes = file.Length,
            Scope = AdminContentScope
        };
    }
}
