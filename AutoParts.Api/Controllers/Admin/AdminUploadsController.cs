using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Api.Common.Storage;
using AutoParts.Business.Features.Admin.Dtos;
using AutoParts.Business.Features.Admin.Interfaces;
using AutoParts.Business.Common.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AutoParts.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin/uploads")]
public class AdminUploadsController : ControllerBase
{
    private const string AdminContentScope = "admin-content";

    private readonly IAdminService _adminService;
    private readonly IFileStorageService _fileStorageService;
    private readonly FileStorageOptions _storageOptions;
    private readonly IWebHostEnvironment _environment;

    public AdminUploadsController(
        IAdminService adminService,
        IFileStorageService fileStorageService,
        IOptions<FileStorageOptions> storageOptions,
        IWebHostEnvironment environment)
    {
        _adminService = adminService;
        _fileStorageService = fileStorageService;
        _storageOptions = storageOptions.Value;
        _environment = environment;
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

    [HttpGet("orphans")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetOrphanCandidates(
        [FromQuery] AdminUploadOrphanQuery query,
        CancellationToken cancellationToken)
    {
        query ??= new AdminUploadOrphanQuery();
        var provider = string.IsNullOrWhiteSpace(_storageOptions.Provider)
            ? "Local"
            : _storageOptions.Provider.Trim();

        if (!provider.Equals("Local", StringComparison.OrdinalIgnoreCase))
        {
            return Ok(new AdminUploadOrphanResponse
            {
                Page = Math.Max(query.Page, 1),
                PageSize = Math.Clamp(query.PageSize, 1, 100),
                Provider = provider,
                IsAvailable = false,
                Message = "Orphan scan unavailable for current provider."
            });
        }

        var rootPath = ResolveLocalUploadsRootPath();
        if (!Directory.Exists(rootPath))
        {
            return Ok(new AdminUploadOrphanResponse
            {
                Page = Math.Max(query.Page, 1),
                PageSize = Math.Clamp(query.PageSize, 1, 100),
                Provider = provider,
                IsAvailable = true,
                Message = "Local uploads root does not exist."
            });
        }

        var referencesResult = await _adminService.GetUploadReferenceSetAsync(cancellationToken);
        if (!referencesResult.Succeeded)
        {
            return referencesResult.ToActionResult(this);
        }

        var references = referencesResult.Data?.References ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var candidates = Directory.EnumerateFiles(rootPath, "*", SearchOption.AllDirectories)
            .Select(filePath => CreateOrphanCandidate(rootPath, filePath, references))
            .Where(candidate => candidate is not null)
            .Select(candidate => candidate!)
            .Where(candidate => string.IsNullOrWhiteSpace(query.Scope) ||
                candidate.Scope.Equals(query.Scope.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(candidate => candidate.LastModified ?? DateTime.MinValue)
            .ThenBy(candidate => candidate.RelativePath, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);
        var totalCount = candidates.Count;
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        return Ok(new AdminUploadOrphanResponse
        {
            Items = candidates.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            Provider = provider,
            IsAvailable = true,
            Message = "Read-only orphan candidates scan completed."
        });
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

    private string ResolveLocalUploadsRootPath()
    {
        var configuredRoot = string.IsNullOrWhiteSpace(_storageOptions.RootPath)
            ? "uploads"
            : _storageOptions.RootPath.Trim().TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        var contentRoot = Path.GetFullPath(_environment.ContentRootPath);
        var rootPath = Path.GetFullPath(Path.Combine(contentRoot, configuredRoot));

        if (!rootPath.StartsWith(contentRoot, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Configured upload root path is outside the content root.");
        }

        return rootPath;
    }

    private AdminUploadOrphanItemDto? CreateOrphanCandidate(
        string rootPath,
        string filePath,
        HashSet<string> references)
    {
        var relativePath = Path.GetRelativePath(rootPath, filePath).Replace('\\', '/');
        var publicRelativePath = CombinePublicPath(_storageOptions.PublicBasePath, relativePath);
        var referenceKeys = new[]
        {
            relativePath,
            relativePath.TrimStart('/'),
            publicRelativePath,
            publicRelativePath.TrimStart('/')
        };

        if (referenceKeys.Any(references.Contains))
        {
            return null;
        }

        var info = new FileInfo(filePath);
        var scope = relativePath.Split('/', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "unknown";
        var isMessageAttachment = scope.Equals("message-attachments", StringComparison.OrdinalIgnoreCase);
        var isAdminContent = scope.Equals(AdminContentScope, StringComparison.OrdinalIgnoreCase);

        return new AdminUploadOrphanItemDto
        {
            Scope = scope,
            RelativePath = relativePath,
            PublicUrl = isMessageAttachment ? null : publicRelativePath,
            FileName = info.Name,
            Extension = info.Extension,
            SizeInBytes = info.Length,
            LastModified = info.LastWriteTimeUtc,
            Reason = isAdminContent ? "Untracked admin content" : "No DB reference found",
            PrivacyLevel = isMessageAttachment ? "private-metadata-only" : "public-safe"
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
