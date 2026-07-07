using System.Globalization;
using System.Text;
using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Catalog.Admin.Dtos;
using AutoParts.Business.Features.Catalog.Admin.Interfaces;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Localization;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Entities.Vehicle;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Catalog.Admin.Services;

public class AdminCatalogService : IAdminCatalogService
{
    private static readonly string[] SupportedLanguageCodes = { "az", "ru", "en" };

    private readonly IUnitOfWork _unitOfWork;
    private readonly IBusinessLocalizer _localizer;

    public AdminCatalogService(IUnitOfWork unitOfWork, IBusinessLocalizer localizer)
    {
        _unitOfWork = unitOfWork;
        _localizer = localizer;
    }

    // ------------------------- Part Categories -------------------------

    public async Task<ServiceResult<List<AdminPartCategoryDto>>> GetPartCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _unitOfWork.Repository<PartCategory>()
            .Query()
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

        var ids = categories.Select(c => c.Id).ToList();
        var translations = await GetNameTranslationsAsync(nameof(PartCategory), ids, cancellationToken);
        var subCounts = await _unitOfWork.Repository<PartSubCategory>()
            .Query()
            .AsNoTracking()
            .Where(s => ids.Contains(s.PartCategoryId))
            .GroupBy(s => s.PartCategoryId)
            .Select(g => new { Id = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var counts = subCounts.ToDictionary(x => x.Id, x => x.Count);

        var items = categories.Select(c => new AdminPartCategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Slug = c.Slug,
            Description = c.Description,
            IconUrl = c.IconUrl,
            DisplayOrder = c.DisplayOrder,
            IsActive = c.IsActive,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt,
            SubCategoryCount = counts.TryGetValue(c.Id, out var n) ? n : 0,
            NameTranslations = translations.TryGetValue(c.Id, out var t) ? t : new Dictionary<string, string>()
        }).ToList();

        return ServiceResult<List<AdminPartCategoryDto>>.Success(items, _localizer["Catalog.PartCategoriesLoaded"]);
    }

    public async Task<ServiceResult<AdminPartCategoryDto>> CreatePartCategoryAsync(SaveCatalogItemRequest request, CancellationToken cancellationToken = default)
    {
        var errors = await ValidateCommonAsync(request, cancellationToken);
        if (errors.Count > 0) return ServiceResult<AdminPartCategoryDto>.Failure(errors);

        var name = ResolvePrimaryName(request);
        var slug = ResolveSlug(request.Slug, name);

        var exists = await _unitOfWork.Repository<PartCategory>()
            .Query().AnyAsync(c => c.Name == name || c.Slug == slug, cancellationToken);
        if (exists) return ServiceResult<AdminPartCategoryDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        var entity = new PartCategory
        {
            Name = name,
            Slug = slug,
            Description = request.Description,
            IconUrl = request.IconUrl,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };
        await _unitOfWork.Repository<PartCategory>().AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await UpsertNameTranslationsAsync(nameof(PartCategory), entity.Id, request.NameTranslations, cancellationToken);

        return (await GetPartCategoryDtoAsync(entity.Id, cancellationToken))!;
    }

    public async Task<ServiceResult<AdminPartCategoryDto>> UpdatePartCategoryAsync(int id, SaveCatalogItemRequest request, CancellationToken cancellationToken = default)
    {
        var errors = await ValidateCommonAsync(request, cancellationToken);
        if (errors.Count > 0) return ServiceResult<AdminPartCategoryDto>.Failure(errors);

        var entity = await _unitOfWork.Repository<PartCategory>().Query()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (entity is null) return ServiceResult<AdminPartCategoryDto>.Failure(_localizer["Catalog.PartCategoryNotFound"]);

        var name = ResolvePrimaryName(request);
        var slug = ResolveSlug(request.Slug, name);

        var duplicate = await _unitOfWork.Repository<PartCategory>()
            .Query().AnyAsync(c => c.Id != id && (c.Name == name || c.Slug == slug), cancellationToken);
        if (duplicate) return ServiceResult<AdminPartCategoryDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        entity.Name = name;
        entity.Slug = slug;
        entity.Description = request.Description;
        entity.IconUrl = request.IconUrl;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<PartCategory>().Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await UpsertNameTranslationsAsync(nameof(PartCategory), entity.Id, request.NameTranslations, cancellationToken);

        return (await GetPartCategoryDtoAsync(entity.Id, cancellationToken))!;
    }

    public async Task<ServiceResult<AdminPartCategoryDto>> SetPartCategoryStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Repository<PartCategory>().Query()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (entity is null) return ServiceResult<AdminPartCategoryDto>.Failure(_localizer["Catalog.PartCategoryNotFound"]);

        if (!isActive)
        {
            var hasActiveSubs = await _unitOfWork.Repository<PartSubCategory>()
                .Query().AnyAsync(s => s.PartCategoryId == id && s.IsActive, cancellationToken);
            if (hasActiveSubs)
                return ServiceResult<AdminPartCategoryDto>.Failure(_localizer["Catalog.HasActiveSubCategories"]);
        }

        entity.IsActive = isActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<PartCategory>().Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return (await GetPartCategoryDtoAsync(entity.Id, cancellationToken))!;
    }

    private async Task<ServiceResult<AdminPartCategoryDto>?> GetPartCategoryDtoAsync(int id, CancellationToken ct)
    {
        var entity = await _unitOfWork.Repository<PartCategory>().Query().AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null) return ServiceResult<AdminPartCategoryDto>.Failure(_localizer["Catalog.PartCategoryNotFound"]);
        var translations = await GetNameTranslationsAsync(nameof(PartCategory), new[] { id }, ct);
        var subCount = await _unitOfWork.Repository<PartSubCategory>().Query()
            .CountAsync(s => s.PartCategoryId == id, ct);
        return ServiceResult<AdminPartCategoryDto>.Success(new AdminPartCategoryDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Slug = entity.Slug,
            Description = entity.Description,
            IconUrl = entity.IconUrl,
            DisplayOrder = entity.DisplayOrder,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            SubCategoryCount = subCount,
            NameTranslations = translations.TryGetValue(id, out var t) ? t : new Dictionary<string, string>()
        }, _localizer["Catalog.PartCategoriesLoaded"]);
    }

    // ------------------------- Part SubCategories -------------------------

    public async Task<ServiceResult<List<AdminPartSubCategoryDto>>> GetPartSubCategoriesAsync(int? partCategoryId, CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Repository<PartSubCategory>().Query().AsNoTracking()
            .Include(s => s.PartCategory).AsQueryable();
        if (partCategoryId.HasValue) query = query.Where(s => s.PartCategoryId == partCategoryId.Value);

        var items = await query
            .OrderBy(s => s.PartCategoryId).ThenBy(s => s.DisplayOrder).ThenBy(s => s.Name)
            .ToListAsync(cancellationToken);

        var translations = await GetNameTranslationsAsync(nameof(PartSubCategory),
            items.Select(s => s.Id).ToList(), cancellationToken);

        var dtos = items.Select(s => new AdminPartSubCategoryDto
        {
            Id = s.Id,
            PartCategoryId = s.PartCategoryId,
            PartCategoryName = s.PartCategory?.Name,
            Name = s.Name,
            Slug = s.Slug,
            Description = s.Description,
            IconUrl = s.IconUrl,
            DisplayOrder = s.DisplayOrder,
            IsActive = s.IsActive,
            CreatedAt = s.CreatedAt,
            UpdatedAt = s.UpdatedAt,
            NameTranslations = translations.TryGetValue(s.Id, out var t) ? t : new Dictionary<string, string>()
        }).ToList();
        return ServiceResult<List<AdminPartSubCategoryDto>>.Success(dtos, _localizer["Catalog.SubCategoriesLoaded"]);
    }

    public async Task<ServiceResult<AdminPartSubCategoryDto>> CreatePartSubCategoryAsync(SaveCatalogItemRequest request, CancellationToken cancellationToken = default)
    {
        var errors = await ValidateCommonAsync(request, cancellationToken);
        if (request.PartCategoryId is null || request.PartCategoryId <= 0)
            errors.Add(_localizer["Catalog.PartCategoryRequired"]);
        else
        {
            var parent = await _unitOfWork.Repository<PartCategory>().Query()
                .FirstOrDefaultAsync(c => c.Id == request.PartCategoryId.Value, cancellationToken);
            if (parent is null) errors.Add(_localizer["Catalog.PartCategoryNotFound"]);
        }
        if (errors.Count > 0) return ServiceResult<AdminPartSubCategoryDto>.Failure(errors);

        var name = ResolvePrimaryName(request);
        var slug = ResolveSlug(request.Slug, name);
        var pcid = request.PartCategoryId!.Value;

        var duplicate = await _unitOfWork.Repository<PartSubCategory>().Query()
            .AnyAsync(s => s.PartCategoryId == pcid && (s.Name == name || s.Slug == slug), cancellationToken);
        if (duplicate) return ServiceResult<AdminPartSubCategoryDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        var entity = new PartSubCategory
        {
            PartCategoryId = pcid,
            Name = name,
            Slug = slug,
            Description = request.Description,
            IconUrl = request.IconUrl,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };
        await _unitOfWork.Repository<PartSubCategory>().AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await UpsertNameTranslationsAsync(nameof(PartSubCategory), entity.Id, request.NameTranslations, cancellationToken);

        return await LoadSubCategoryDtoAsync(entity.Id, cancellationToken);
    }

    public async Task<ServiceResult<AdminPartSubCategoryDto>> UpdatePartSubCategoryAsync(int id, SaveCatalogItemRequest request, CancellationToken cancellationToken = default)
    {
        var errors = await ValidateCommonAsync(request, cancellationToken);
        if (errors.Count > 0) return ServiceResult<AdminPartSubCategoryDto>.Failure(errors);

        var entity = await _unitOfWork.Repository<PartSubCategory>().Query()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (entity is null) return ServiceResult<AdminPartSubCategoryDto>.Failure(_localizer["Catalog.SubCategoryNotFound"]);

        var name = ResolvePrimaryName(request);
        var slug = ResolveSlug(request.Slug, name);
        var pcid = request.PartCategoryId ?? entity.PartCategoryId;

        var duplicate = await _unitOfWork.Repository<PartSubCategory>().Query()
            .AnyAsync(s => s.Id != id && s.PartCategoryId == pcid && (s.Name == name || s.Slug == slug), cancellationToken);
        if (duplicate) return ServiceResult<AdminPartSubCategoryDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        entity.PartCategoryId = pcid;
        entity.Name = name;
        entity.Slug = slug;
        entity.Description = request.Description;
        entity.IconUrl = request.IconUrl;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<PartSubCategory>().Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await UpsertNameTranslationsAsync(nameof(PartSubCategory), entity.Id, request.NameTranslations, cancellationToken);

        return await LoadSubCategoryDtoAsync(entity.Id, cancellationToken);
    }

    public async Task<ServiceResult<AdminPartSubCategoryDto>> SetPartSubCategoryStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Repository<PartSubCategory>().Query()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (entity is null) return ServiceResult<AdminPartSubCategoryDto>.Failure(_localizer["Catalog.SubCategoryNotFound"]);
        entity.IsActive = isActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<PartSubCategory>().Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await LoadSubCategoryDtoAsync(entity.Id, cancellationToken);
    }

    private async Task<ServiceResult<AdminPartSubCategoryDto>> LoadSubCategoryDtoAsync(int id, CancellationToken ct)
    {
        var e = await _unitOfWork.Repository<PartSubCategory>().Query().AsNoTracking()
            .Include(s => s.PartCategory)
            .FirstOrDefaultAsync(s => s.Id == id, ct);
        if (e is null) return ServiceResult<AdminPartSubCategoryDto>.Failure(_localizer["Catalog.SubCategoryNotFound"]);
        var translations = await GetNameTranslationsAsync(nameof(PartSubCategory), new[] { id }, ct);
        return ServiceResult<AdminPartSubCategoryDto>.Success(new AdminPartSubCategoryDto
        {
            Id = e.Id,
            PartCategoryId = e.PartCategoryId,
            PartCategoryName = e.PartCategory?.Name,
            Name = e.Name,
            Slug = e.Slug,
            Description = e.Description,
            IconUrl = e.IconUrl,
            DisplayOrder = e.DisplayOrder,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            NameTranslations = translations.TryGetValue(id, out var t) ? t : new Dictionary<string, string>()
        }, _localizer["Catalog.SubCategoriesLoaded"]);
    }

    // ------------------------- Brands -------------------------

    public async Task<ServiceResult<List<AdminBrandDto>>> GetBrandsAsync(CancellationToken cancellationToken = default)
    {
        var brands = await _unitOfWork.Repository<Brand>().Query().AsNoTracking()
            .OrderBy(b => b.DisplayOrder).ThenBy(b => b.Name)
            .ToListAsync(cancellationToken);
        var ids = brands.Select(b => b.Id).ToList();
        var translations = await GetNameTranslationsAsync(nameof(Brand), ids, cancellationToken);
        var modelCounts = await _unitOfWork.Repository<CarModel>().Query().AsNoTracking()
            .Where(m => ids.Contains(m.BrandId))
            .GroupBy(m => m.BrandId)
            .Select(g => new { Id = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var counts = modelCounts.ToDictionary(x => x.Id, x => x.Count);

        var items = brands.Select(b => new AdminBrandDto
        {
            Id = b.Id,
            Name = b.Name,
            Slug = b.Slug,
            LogoUrl = b.LogoUrl,
            CountryName = b.CountryName,
            DisplayOrder = b.DisplayOrder,
            IsActive = b.IsActive,
            CreatedAt = b.CreatedAt,
            UpdatedAt = b.UpdatedAt,
            ModelCount = counts.TryGetValue(b.Id, out var n) ? n : 0,
            NameTranslations = translations.TryGetValue(b.Id, out var t) ? t : new Dictionary<string, string>()
        }).ToList();
        return ServiceResult<List<AdminBrandDto>>.Success(items, _localizer["Catalog.BrandsLoaded"]);
    }

    public async Task<ServiceResult<AdminBrandDto>> CreateBrandAsync(SaveCatalogItemRequest request, CancellationToken cancellationToken = default)
    {
        var errors = await ValidateCommonAsync(request, cancellationToken);
        if (errors.Count > 0) return ServiceResult<AdminBrandDto>.Failure(errors);

        var name = ResolvePrimaryName(request);
        var slug = ResolveSlug(request.Slug, name);
        var duplicate = await _unitOfWork.Repository<Brand>().Query()
            .AnyAsync(b => b.Name == name || b.Slug == slug, cancellationToken);
        if (duplicate) return ServiceResult<AdminBrandDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        var entity = new Brand
        {
            Name = name,
            Slug = slug,
            LogoUrl = request.LogoUrl,
            CountryName = request.CountryName,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };
        await _unitOfWork.Repository<Brand>().AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await UpsertNameTranslationsAsync(nameof(Brand), entity.Id, request.NameTranslations, cancellationToken);
        return await LoadBrandDtoAsync(entity.Id, cancellationToken);
    }

    public async Task<ServiceResult<AdminBrandDto>> UpdateBrandAsync(int id, SaveCatalogItemRequest request, CancellationToken cancellationToken = default)
    {
        var errors = await ValidateCommonAsync(request, cancellationToken);
        if (errors.Count > 0) return ServiceResult<AdminBrandDto>.Failure(errors);

        var entity = await _unitOfWork.Repository<Brand>().Query()
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (entity is null) return ServiceResult<AdminBrandDto>.Failure(_localizer["Catalog.BrandNotFound"]);

        var name = ResolvePrimaryName(request);
        var slug = ResolveSlug(request.Slug, name);
        var duplicate = await _unitOfWork.Repository<Brand>().Query()
            .AnyAsync(b => b.Id != id && (b.Name == name || b.Slug == slug), cancellationToken);
        if (duplicate) return ServiceResult<AdminBrandDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        entity.Name = name;
        entity.Slug = slug;
        entity.LogoUrl = request.LogoUrl;
        entity.CountryName = request.CountryName;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<Brand>().Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await UpsertNameTranslationsAsync(nameof(Brand), entity.Id, request.NameTranslations, cancellationToken);
        return await LoadBrandDtoAsync(entity.Id, cancellationToken);
    }

    public async Task<ServiceResult<AdminBrandDto>> SetBrandStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Repository<Brand>().Query()
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (entity is null) return ServiceResult<AdminBrandDto>.Failure(_localizer["Catalog.BrandNotFound"]);
        entity.IsActive = isActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<Brand>().Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await LoadBrandDtoAsync(entity.Id, cancellationToken);
    }

    private async Task<ServiceResult<AdminBrandDto>> LoadBrandDtoAsync(int id, CancellationToken ct)
    {
        var e = await _unitOfWork.Repository<Brand>().Query().AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, ct);
        if (e is null) return ServiceResult<AdminBrandDto>.Failure(_localizer["Catalog.BrandNotFound"]);
        var translations = await GetNameTranslationsAsync(nameof(Brand), new[] { id }, ct);
        var modelCount = await _unitOfWork.Repository<CarModel>().Query().CountAsync(m => m.BrandId == id, ct);
        return ServiceResult<AdminBrandDto>.Success(new AdminBrandDto
        {
            Id = e.Id,
            Name = e.Name,
            Slug = e.Slug,
            LogoUrl = e.LogoUrl,
            CountryName = e.CountryName,
            DisplayOrder = e.DisplayOrder,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            ModelCount = modelCount,
            NameTranslations = translations.TryGetValue(id, out var t) ? t : new Dictionary<string, string>()
        }, _localizer["Catalog.BrandsLoaded"]);
    }

    // ------------------------- Cities -------------------------

    public async Task<ServiceResult<List<AdminCityDto>>> GetCitiesAsync(CancellationToken cancellationToken = default)
    {
        var cities = await _unitOfWork.Repository<City>().Query().AsNoTracking()
            .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);
        var ids = cities.Select(c => c.Id).ToList();
        var translations = await GetNameTranslationsAsync(nameof(City), ids, cancellationToken);

        var items = cities.Select(c => new AdminCityDto
        {
            Id = c.Id,
            Name = c.Name,
            Slug = c.Slug,
            DisplayOrder = c.DisplayOrder,
            IsActive = c.IsActive,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt,
            NameTranslations = translations.TryGetValue(c.Id, out var t) ? t : new Dictionary<string, string>()
        }).ToList();
        return ServiceResult<List<AdminCityDto>>.Success(items, _localizer["Catalog.CitiesLoaded"]);
    }

    public async Task<ServiceResult<AdminCityDto>> CreateCityAsync(SaveCatalogItemRequest request, CancellationToken cancellationToken = default)
    {
        var errors = await ValidateCommonAsync(request, cancellationToken);
        if (errors.Count > 0) return ServiceResult<AdminCityDto>.Failure(errors);

        var name = ResolvePrimaryName(request);
        var slug = ResolveSlug(request.Slug, name);
        var duplicate = await _unitOfWork.Repository<City>().Query()
            .AnyAsync(c => c.Name == name || c.Slug == slug, cancellationToken);
        if (duplicate) return ServiceResult<AdminCityDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        var entity = new City
        {
            Name = name,
            Slug = slug,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };
        await _unitOfWork.Repository<City>().AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await UpsertNameTranslationsAsync(nameof(City), entity.Id, request.NameTranslations, cancellationToken);
        return await LoadCityDtoAsync(entity.Id, cancellationToken);
    }

    public async Task<ServiceResult<AdminCityDto>> UpdateCityAsync(int id, SaveCatalogItemRequest request, CancellationToken cancellationToken = default)
    {
        var errors = await ValidateCommonAsync(request, cancellationToken);
        if (errors.Count > 0) return ServiceResult<AdminCityDto>.Failure(errors);

        var entity = await _unitOfWork.Repository<City>().Query()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (entity is null) return ServiceResult<AdminCityDto>.Failure(_localizer["Catalog.CityNotFound"]);

        var name = ResolvePrimaryName(request);
        var slug = ResolveSlug(request.Slug, name);
        var duplicate = await _unitOfWork.Repository<City>().Query()
            .AnyAsync(c => c.Id != id && (c.Name == name || c.Slug == slug), cancellationToken);
        if (duplicate) return ServiceResult<AdminCityDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        entity.Name = name;
        entity.Slug = slug;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<City>().Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await UpsertNameTranslationsAsync(nameof(City), entity.Id, request.NameTranslations, cancellationToken);
        return await LoadCityDtoAsync(entity.Id, cancellationToken);
    }

    public async Task<ServiceResult<AdminCityDto>> SetCityStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Repository<City>().Query()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (entity is null) return ServiceResult<AdminCityDto>.Failure(_localizer["Catalog.CityNotFound"]);
        entity.IsActive = isActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<City>().Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await LoadCityDtoAsync(entity.Id, cancellationToken);
    }

    private async Task<ServiceResult<AdminCityDto>> LoadCityDtoAsync(int id, CancellationToken ct)
    {
        var e = await _unitOfWork.Repository<City>().Query().AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);
        if (e is null) return ServiceResult<AdminCityDto>.Failure(_localizer["Catalog.CityNotFound"]);
        var translations = await GetNameTranslationsAsync(nameof(City), new[] { id }, ct);
        return ServiceResult<AdminCityDto>.Success(new AdminCityDto
        {
            Id = e.Id,
            Name = e.Name,
            Slug = e.Slug,
            DisplayOrder = e.DisplayOrder,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            NameTranslations = translations.TryGetValue(id, out var t) ? t : new Dictionary<string, string>()
        }, _localizer["Catalog.CitiesLoaded"]);
    }

    // ------------------------- Shared helpers -------------------------

    private Task<List<string>> ValidateCommonAsync(SaveCatalogItemRequest request, CancellationToken _)
    {
        var errors = new List<string>();
        if (request is null) { errors.Add(_localizer["Common.ValidationFailed"]); return Task.FromResult(errors); }

        var az = request.NameTranslations is not null && request.NameTranslations.TryGetValue("az", out var azValue)
            ? azValue?.Trim() : null;

        if (string.IsNullOrWhiteSpace(az) && string.IsNullOrWhiteSpace(request.Name))
            errors.Add(_localizer["Catalog.AzNameRequired"]);

        return Task.FromResult(errors);
    }

    private static string ResolvePrimaryName(SaveCatalogItemRequest request)
    {
        if (request.NameTranslations is not null &&
            request.NameTranslations.TryGetValue("az", out var az) &&
            !string.IsNullOrWhiteSpace(az))
            return az.Trim();
        return (request.Name ?? string.Empty).Trim();
    }

    private static string ResolveSlug(string? providedSlug, string name)
    {
        var candidate = string.IsNullOrWhiteSpace(providedSlug) ? name : providedSlug!;
        return Slugify(candidate);
    }

    private static string Slugify(string value)
    {
        var normalized = value.Trim().ToLowerInvariant()
            .Replace('ə', 'e').Replace('ı', 'i').Replace('ö', 'o').Replace('ü', 'u')
            .Replace('ğ', 'g').Replace('ş', 's').Replace('ç', 'c');
        var builder = new StringBuilder(normalized.Length);
        var previousDash = false;
        foreach (var character in normalized.Normalize(NormalizationForm.FormD))
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(character);
            if (category == UnicodeCategory.NonSpacingMark) continue;
            if (char.IsLetterOrDigit(character))
            {
                builder.Append(character);
                previousDash = false;
                continue;
            }
            if (!previousDash) { builder.Append('-'); previousDash = true; }
        }
        var slug = builder.ToString().Trim('-');
        return string.IsNullOrWhiteSpace(slug) ? "item" : slug;
    }

    private async Task<Dictionary<int, Dictionary<string, string>>> GetNameTranslationsAsync(
        string entityName, IReadOnlyCollection<int> entityIds, CancellationToken cancellationToken)
    {
        if (entityIds.Count == 0) return new();
        var translations = await _unitOfWork.Repository<EntityTranslation>().Query().AsNoTracking()
            .Include(t => t.Language)
            .Where(t => t.IsActive
                && t.EntityName == entityName
                && t.FieldName == "Name"
                && entityIds.Contains(t.EntityId))
            .ToListAsync(cancellationToken);

        return translations
            .Where(t => !string.IsNullOrWhiteSpace(t.Language?.Code))
            .GroupBy(t => t.EntityId)
            .ToDictionary(g => g.Key, g => g.GroupBy(x => x.Language.Code)
                .ToDictionary(gg => gg.Key, gg => gg.First().Value));
    }

    private async Task UpsertNameTranslationsAsync(
        string entityName, int entityId, Dictionary<string, string>? translations, CancellationToken cancellationToken)
    {
        if (translations is null || translations.Count == 0) return;

        var languages = await _unitOfWork.Repository<Language>().Query().AsNoTracking()
            .Where(l => l.IsActive)
            .ToListAsync(cancellationToken);
        var languageByCode = languages.ToDictionary(l => l.Code.ToLowerInvariant(), l => l);

        foreach (var pair in translations)
        {
            var code = pair.Key?.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(code) || !SupportedLanguageCodes.Contains(code)) continue;
            if (!languageByCode.TryGetValue(code, out var language)) continue;
            var value = pair.Value?.Trim();
            if (string.IsNullOrWhiteSpace(value)) continue;

            var existing = await _unitOfWork.Repository<EntityTranslation>().Query()
                .FirstOrDefaultAsync(t => t.EntityName == entityName
                    && t.EntityId == entityId
                    && t.FieldName == "Name"
                    && t.LanguageId == language.Id, cancellationToken);

            if (existing is null)
            {
                await _unitOfWork.Repository<EntityTranslation>().AddAsync(new EntityTranslation
                {
                    EntityName = entityName,
                    EntityId = entityId,
                    FieldName = "Name",
                    LanguageId = language.Id,
                    Value = value,
                    IsActive = true
                }, cancellationToken);
            }
            else
            {
                existing.Value = value;
                existing.IsActive = true;
                existing.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.Repository<EntityTranslation>().Update(existing);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
