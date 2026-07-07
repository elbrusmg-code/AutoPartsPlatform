using System.Globalization;
using System.Text;
using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Catalog.Admin.Dtos;
using AutoParts.Business.Features.Catalog.Admin.Interfaces;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Localization;
using AutoParts.Core.Entities.Vehicle;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Catalog.Admin.Services;

public class AdminVehicleCatalogService : IAdminVehicleCatalogService
{
    private static readonly string[] SupportedLanguageCodes = { "az", "ru", "en" };

    private readonly IUnitOfWork _unitOfWork;
    private readonly IBusinessLocalizer _localizer;

    public AdminVehicleCatalogService(IUnitOfWork unitOfWork, IBusinessLocalizer localizer)
    {
        _unitOfWork = unitOfWork;
        _localizer = localizer;
    }

    // ------------------------- Car Models -------------------------

    public async Task<ServiceResult<List<AdminCarModelDto>>> GetCarModelsAsync(int? brandId, CancellationToken ct = default)
    {
        var query = _unitOfWork.Repository<CarModel>().Query().AsNoTracking().Include(m => m.Brand).AsQueryable();
        if (brandId.HasValue) query = query.Where(m => m.BrandId == brandId.Value);

        var models = await query
            .OrderBy(m => m.BrandId).ThenBy(m => m.DisplayOrder).ThenBy(m => m.Name)
            .ToListAsync(ct);
        var ids = models.Select(m => m.Id).ToList();
        var translations = await GetNameTranslationsAsync(nameof(CarModel), ids, ct);
        var genCounts = await _unitOfWork.Repository<CarGeneration>().Query().AsNoTracking()
            .Where(g => ids.Contains(g.CarModelId))
            .GroupBy(g => g.CarModelId)
            .Select(g => new { Id = g.Key, Count = g.Count() })
            .ToListAsync(ct);
        var counts = genCounts.ToDictionary(x => x.Id, x => x.Count);

        var items = models.Select(m => new AdminCarModelDto
        {
            Id = m.Id,
            BrandId = m.BrandId,
            BrandName = m.Brand?.Name,
            Name = m.Name,
            Slug = m.Slug,
            DisplayName = m.DisplayName,
            DisplayOrder = m.DisplayOrder,
            IsActive = m.IsActive,
            CreatedAt = m.CreatedAt,
            UpdatedAt = m.UpdatedAt,
            GenerationCount = counts.TryGetValue(m.Id, out var n) ? n : 0,
            NameTranslations = translations.TryGetValue(m.Id, out var t) ? t : new()
        }).ToList();
        return ServiceResult<List<AdminCarModelDto>>.Success(items, _localizer["Catalog.ModelsLoaded"]);
    }

    public async Task<ServiceResult<AdminCarModelDto>> CreateCarModelAsync(SaveCatalogItemRequest request, CancellationToken ct = default)
    {
        var errors = ValidateCommon(request);
        if (request.BrandId is null || request.BrandId <= 0) errors.Add(_localizer["Catalog.BrandNotFound"]);
        else if (!await _unitOfWork.Repository<Brand>().Query().AnyAsync(b => b.Id == request.BrandId.Value, ct))
            errors.Add(_localizer["Catalog.BrandNotFound"]);
        if (errors.Count > 0) return ServiceResult<AdminCarModelDto>.Failure(errors);

        var name = ResolvePrimaryName(request);
        var slug = ResolveSlug(request.Slug, name);
        var brandId = request.BrandId!.Value;

        if (await _unitOfWork.Repository<CarModel>().Query().AnyAsync(m => m.BrandId == brandId && (m.Name == name || m.Slug == slug), ct))
            return ServiceResult<AdminCarModelDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        var entity = new CarModel
        {
            BrandId = brandId,
            Name = name,
            Slug = slug,
            DisplayName = request.DisplayName,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };
        await _unitOfWork.Repository<CarModel>().AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await UpsertNameTranslationsAsync(nameof(CarModel), entity.Id, request.NameTranslations, ct);
        return await LoadCarModelAsync(entity.Id, ct);
    }

    public async Task<ServiceResult<AdminCarModelDto>> UpdateCarModelAsync(int id, SaveCatalogItemRequest request, CancellationToken ct = default)
    {
        var errors = ValidateCommon(request);
        if (errors.Count > 0) return ServiceResult<AdminCarModelDto>.Failure(errors);
        var entity = await _unitOfWork.Repository<CarModel>().Query().FirstOrDefaultAsync(m => m.Id == id, ct);
        if (entity is null) return ServiceResult<AdminCarModelDto>.Failure(_localizer["Catalog.CarModelNotFound"]);

        var brandId = request.BrandId ?? entity.BrandId;
        if (!await _unitOfWork.Repository<Brand>().Query().AnyAsync(b => b.Id == brandId, ct))
            return ServiceResult<AdminCarModelDto>.Failure(_localizer["Catalog.BrandNotFound"]);

        var name = ResolvePrimaryName(request);
        var slug = ResolveSlug(request.Slug, name);
        if (await _unitOfWork.Repository<CarModel>().Query().AnyAsync(m => m.Id != id && m.BrandId == brandId && (m.Name == name || m.Slug == slug), ct))
            return ServiceResult<AdminCarModelDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        entity.BrandId = brandId;
        entity.Name = name;
        entity.Slug = slug;
        entity.DisplayName = request.DisplayName;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<CarModel>().Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        await UpsertNameTranslationsAsync(nameof(CarModel), entity.Id, request.NameTranslations, ct);
        return await LoadCarModelAsync(entity.Id, ct);
    }

    public async Task<ServiceResult<AdminCarModelDto>> SetCarModelStatusAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var entity = await _unitOfWork.Repository<CarModel>().Query().FirstOrDefaultAsync(m => m.Id == id, ct);
        if (entity is null) return ServiceResult<AdminCarModelDto>.Failure(_localizer["Catalog.CarModelNotFound"]);
        entity.IsActive = isActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<CarModel>().Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return await LoadCarModelAsync(entity.Id, ct);
    }

    private async Task<ServiceResult<AdminCarModelDto>> LoadCarModelAsync(int id, CancellationToken ct)
    {
        var e = await _unitOfWork.Repository<CarModel>().Query().AsNoTracking().Include(m => m.Brand)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
        if (e is null) return ServiceResult<AdminCarModelDto>.Failure(_localizer["Catalog.CarModelNotFound"]);
        var translations = await GetNameTranslationsAsync(nameof(CarModel), new[] { id }, ct);
        var genCount = await _unitOfWork.Repository<CarGeneration>().Query().CountAsync(g => g.CarModelId == id, ct);
        return ServiceResult<AdminCarModelDto>.Success(new AdminCarModelDto
        {
            Id = e.Id,
            BrandId = e.BrandId,
            BrandName = e.Brand?.Name,
            Name = e.Name,
            Slug = e.Slug,
            DisplayName = e.DisplayName,
            DisplayOrder = e.DisplayOrder,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            GenerationCount = genCount,
            NameTranslations = translations.TryGetValue(id, out var t) ? t : new()
        }, _localizer["Catalog.ModelsLoaded"]);
    }

    // ------------------------- Car Generations -------------------------

    public async Task<ServiceResult<List<AdminCarGenerationDto>>> GetCarGenerationsAsync(int? carModelId, CancellationToken ct = default)
    {
        var q = _unitOfWork.Repository<CarGeneration>().Query().AsNoTracking().Include(g => g.CarModel).AsQueryable();
        if (carModelId.HasValue) q = q.Where(g => g.CarModelId == carModelId.Value);
        var list = await q.OrderBy(g => g.CarModelId).ThenBy(g => g.DisplayOrder).ThenBy(g => g.Name).ToListAsync(ct);
        var translations = await GetNameTranslationsAsync(nameof(CarGeneration), list.Select(g => g.Id).ToList(), ct);
        var items = list.Select(g => new AdminCarGenerationDto
        {
            Id = g.Id,
            CarModelId = g.CarModelId,
            CarModelName = g.CarModel?.Name,
            Name = g.Name,
            MainCode = g.MainCode,
            YearFrom = g.YearFrom,
            YearTo = g.YearTo,
            DisplayOrder = g.DisplayOrder,
            IsActive = g.IsActive,
            CreatedAt = g.CreatedAt,
            UpdatedAt = g.UpdatedAt,
            NameTranslations = translations.TryGetValue(g.Id, out var t) ? t : new()
        }).ToList();
        return ServiceResult<List<AdminCarGenerationDto>>.Success(items, _localizer["Catalog.GenerationsLoaded"]);
    }

    public async Task<ServiceResult<AdminCarGenerationDto>> CreateCarGenerationAsync(SaveCatalogItemRequest request, CancellationToken ct = default)
    {
        var errors = ValidateCommon(request);
        if (request.CarModelId is null || request.CarModelId <= 0) errors.Add(_localizer["Catalog.CarModelNotFound"]);
        else if (!await _unitOfWork.Repository<CarModel>().Query().AnyAsync(m => m.Id == request.CarModelId.Value, ct))
            errors.Add(_localizer["Catalog.CarModelNotFound"]);
        if (errors.Count > 0) return ServiceResult<AdminCarGenerationDto>.Failure(errors);

        var name = ResolvePrimaryName(request);
        var modelId = request.CarModelId!.Value;
        if (await _unitOfWork.Repository<CarGeneration>().Query().AnyAsync(g => g.CarModelId == modelId && g.Name == name, ct))
            return ServiceResult<AdminCarGenerationDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        var entity = new CarGeneration
        {
            CarModelId = modelId,
            Name = name,
            MainCode = request.MainCode,
            YearFrom = request.YearFrom,
            YearTo = request.YearTo,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };
        await _unitOfWork.Repository<CarGeneration>().AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await UpsertNameTranslationsAsync(nameof(CarGeneration), entity.Id, request.NameTranslations, ct);
        return await LoadCarGenerationAsync(entity.Id, ct);
    }

    public async Task<ServiceResult<AdminCarGenerationDto>> UpdateCarGenerationAsync(int id, SaveCatalogItemRequest request, CancellationToken ct = default)
    {
        var errors = ValidateCommon(request);
        if (errors.Count > 0) return ServiceResult<AdminCarGenerationDto>.Failure(errors);
        var entity = await _unitOfWork.Repository<CarGeneration>().Query().FirstOrDefaultAsync(g => g.Id == id, ct);
        if (entity is null) return ServiceResult<AdminCarGenerationDto>.Failure(_localizer["Catalog.CarGenerationNotFound"]);

        var modelId = request.CarModelId ?? entity.CarModelId;
        if (!await _unitOfWork.Repository<CarModel>().Query().AnyAsync(m => m.Id == modelId, ct))
            return ServiceResult<AdminCarGenerationDto>.Failure(_localizer["Catalog.CarModelNotFound"]);
        var name = ResolvePrimaryName(request);
        if (await _unitOfWork.Repository<CarGeneration>().Query().AnyAsync(g => g.Id != id && g.CarModelId == modelId && g.Name == name, ct))
            return ServiceResult<AdminCarGenerationDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        entity.CarModelId = modelId;
        entity.Name = name;
        entity.MainCode = request.MainCode;
        entity.YearFrom = request.YearFrom;
        entity.YearTo = request.YearTo;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<CarGeneration>().Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        await UpsertNameTranslationsAsync(nameof(CarGeneration), entity.Id, request.NameTranslations, ct);
        return await LoadCarGenerationAsync(entity.Id, ct);
    }

    public async Task<ServiceResult<AdminCarGenerationDto>> SetCarGenerationStatusAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var entity = await _unitOfWork.Repository<CarGeneration>().Query().FirstOrDefaultAsync(g => g.Id == id, ct);
        if (entity is null) return ServiceResult<AdminCarGenerationDto>.Failure(_localizer["Catalog.CarGenerationNotFound"]);
        entity.IsActive = isActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<CarGeneration>().Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return await LoadCarGenerationAsync(entity.Id, ct);
    }

    private async Task<ServiceResult<AdminCarGenerationDto>> LoadCarGenerationAsync(int id, CancellationToken ct)
    {
        var e = await _unitOfWork.Repository<CarGeneration>().Query().AsNoTracking().Include(g => g.CarModel)
            .FirstOrDefaultAsync(g => g.Id == id, ct);
        if (e is null) return ServiceResult<AdminCarGenerationDto>.Failure(_localizer["Catalog.CarGenerationNotFound"]);
        var translations = await GetNameTranslationsAsync(nameof(CarGeneration), new[] { id }, ct);
        return ServiceResult<AdminCarGenerationDto>.Success(new AdminCarGenerationDto
        {
            Id = e.Id,
            CarModelId = e.CarModelId,
            CarModelName = e.CarModel?.Name,
            Name = e.Name,
            MainCode = e.MainCode,
            YearFrom = e.YearFrom,
            YearTo = e.YearTo,
            DisplayOrder = e.DisplayOrder,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            NameTranslations = translations.TryGetValue(id, out var t) ? t : new()
        }, _localizer["Catalog.GenerationsLoaded"]);
    }

    // ------------------------- Engine Codes -------------------------

    public async Task<ServiceResult<List<AdminEngineCodeDto>>> GetEngineCodesAsync(int? carModelId, int? carGenerationId, CancellationToken ct = default)
    {
        var q = _unitOfWork.Repository<EngineCode>().Query().AsNoTracking()
            .Include(e => e.CarModel).Include(e => e.CarGeneration).AsQueryable();
        if (carModelId.HasValue) q = q.Where(e => e.CarModelId == carModelId.Value);
        if (carGenerationId.HasValue) q = q.Where(e => e.CarGenerationId == carGenerationId.Value);
        var list = await q.OrderBy(e => e.CarModelId).ThenBy(e => e.Code).ToListAsync(ct);
        var translations = await GetNameTranslationsAsync(nameof(EngineCode), list.Select(x => x.Id).ToList(), ct);
        var items = list.Select(e => new AdminEngineCodeDto
        {
            Id = e.Id,
            CarModelId = e.CarModelId,
            CarModelName = e.CarModel?.Name,
            CarGenerationId = e.CarGenerationId,
            CarGenerationName = e.CarGeneration?.Name,
            Code = e.Code,
            Name = e.Name,
            FuelTypeName = e.FuelTypeName,
            Displacement = ToDecimal(e.Displacement),
            YearFrom = e.YearFrom,
            YearTo = e.YearTo,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            NameTranslations = translations.TryGetValue(e.Id, out var t) ? t : new()
        }).ToList();
        return ServiceResult<List<AdminEngineCodeDto>>.Success(items, _localizer["Catalog.EngineCodesLoaded"]);
    }

    public async Task<ServiceResult<AdminEngineCodeDto>> CreateEngineCodeAsync(SaveCatalogItemRequest request, CancellationToken ct = default)
    {
        var errors = new List<string>();
        var code = (request.Code ?? request.Name)?.Trim();
        if (string.IsNullOrWhiteSpace(code)) errors.Add(_localizer["Catalog.CodeRequired"]);
        if (request.CarModelId is null || request.CarModelId <= 0) errors.Add(_localizer["Catalog.CarModelNotFound"]);
        else if (!await _unitOfWork.Repository<CarModel>().Query().AnyAsync(m => m.Id == request.CarModelId.Value, ct))
            errors.Add(_localizer["Catalog.CarModelNotFound"]);
        if (errors.Count > 0) return ServiceResult<AdminEngineCodeDto>.Failure(errors);

        var modelId = request.CarModelId!.Value;
        if (await _unitOfWork.Repository<EngineCode>().Query().AnyAsync(e => e.CarModelId == modelId && e.Code == code, ct))
            return ServiceResult<AdminEngineCodeDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        var entity = new EngineCode
        {
            CarModelId = modelId,
            CarGenerationId = request.CarGenerationId,
            Code = code!,
            Name = request.NameTranslations != null && request.NameTranslations.TryGetValue("az", out var az) && !string.IsNullOrWhiteSpace(az)
                ? az.Trim() : request.Name?.Trim(),
            FuelTypeName = request.FuelTypeName,
            Displacement = request.Displacement?.ToString(CultureInfo.InvariantCulture),
            YearFrom = request.YearFrom,
            YearTo = request.YearTo,
            IsActive = request.IsActive
        };
        await _unitOfWork.Repository<EngineCode>().AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await UpsertNameTranslationsAsync(nameof(EngineCode), entity.Id, request.NameTranslations, ct);
        return await LoadEngineCodeAsync(entity.Id, ct);
    }

    public async Task<ServiceResult<AdminEngineCodeDto>> UpdateEngineCodeAsync(int id, SaveCatalogItemRequest request, CancellationToken ct = default)
    {
        var entity = await _unitOfWork.Repository<EngineCode>().Query().FirstOrDefaultAsync(e => e.Id == id, ct);
        if (entity is null) return ServiceResult<AdminEngineCodeDto>.Failure(_localizer["Catalog.EngineCodeNotFound"]);

        var code = (request.Code ?? request.Name)?.Trim();
        if (string.IsNullOrWhiteSpace(code)) return ServiceResult<AdminEngineCodeDto>.Failure(_localizer["Catalog.CodeRequired"]);

        var modelId = request.CarModelId ?? entity.CarModelId;
        if (!await _unitOfWork.Repository<CarModel>().Query().AnyAsync(m => m.Id == modelId, ct))
            return ServiceResult<AdminEngineCodeDto>.Failure(_localizer["Catalog.CarModelNotFound"]);
        if (await _unitOfWork.Repository<EngineCode>().Query().AnyAsync(e => e.Id != id && e.CarModelId == modelId && e.Code == code, ct))
            return ServiceResult<AdminEngineCodeDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        entity.CarModelId = modelId;
        entity.CarGenerationId = request.CarGenerationId;
        entity.Code = code!;
        entity.Name = request.NameTranslations != null && request.NameTranslations.TryGetValue("az", out var az) && !string.IsNullOrWhiteSpace(az)
            ? az.Trim() : request.Name?.Trim();
        entity.FuelTypeName = request.FuelTypeName;
        entity.Displacement = request.Displacement?.ToString(CultureInfo.InvariantCulture);
        entity.YearFrom = request.YearFrom;
        entity.YearTo = request.YearTo;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<EngineCode>().Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        await UpsertNameTranslationsAsync(nameof(EngineCode), entity.Id, request.NameTranslations, ct);
        return await LoadEngineCodeAsync(entity.Id, ct);
    }

    public async Task<ServiceResult<AdminEngineCodeDto>> SetEngineCodeStatusAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var entity = await _unitOfWork.Repository<EngineCode>().Query().FirstOrDefaultAsync(e => e.Id == id, ct);
        if (entity is null) return ServiceResult<AdminEngineCodeDto>.Failure(_localizer["Catalog.EngineCodeNotFound"]);
        entity.IsActive = isActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<EngineCode>().Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return await LoadEngineCodeAsync(entity.Id, ct);
    }

    private async Task<ServiceResult<AdminEngineCodeDto>> LoadEngineCodeAsync(int id, CancellationToken ct)
    {
        var e = await _unitOfWork.Repository<EngineCode>().Query().AsNoTracking()
            .Include(x => x.CarModel).Include(x => x.CarGeneration).FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return ServiceResult<AdminEngineCodeDto>.Failure(_localizer["Catalog.EngineCodeNotFound"]);
        var translations = await GetNameTranslationsAsync(nameof(EngineCode), new[] { id }, ct);
        return ServiceResult<AdminEngineCodeDto>.Success(new AdminEngineCodeDto
        {
            Id = e.Id,
            CarModelId = e.CarModelId,
            CarModelName = e.CarModel?.Name,
            CarGenerationId = e.CarGenerationId,
            CarGenerationName = e.CarGeneration?.Name,
            Code = e.Code,
            Name = e.Name,
            FuelTypeName = e.FuelTypeName,
            Displacement = ToDecimal(e.Displacement),
            YearFrom = e.YearFrom,
            YearTo = e.YearTo,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            NameTranslations = translations.TryGetValue(id, out var t) ? t : new()
        }, _localizer["Catalog.EngineCodesLoaded"]);
    }

    // ------------------------- Body Codes -------------------------

    public async Task<ServiceResult<List<AdminBodyCodeDto>>> GetBodyCodesAsync(int? carModelId, int? carGenerationId, CancellationToken ct = default)
    {
        var q = _unitOfWork.Repository<BodyCode>().Query().AsNoTracking()
            .Include(b => b.CarModel).Include(b => b.CarGeneration).AsQueryable();
        if (carModelId.HasValue) q = q.Where(b => b.CarModelId == carModelId.Value);
        if (carGenerationId.HasValue) q = q.Where(b => b.CarGenerationId == carGenerationId.Value);
        var list = await q.OrderBy(b => b.CarModelId).ThenBy(b => b.DisplayOrder).ThenBy(b => b.Code).ToListAsync(ct);
        var translations = await GetNameTranslationsAsync(nameof(BodyCode), list.Select(x => x.Id).ToList(), ct);
        var items = list.Select(b => new AdminBodyCodeDto
        {
            Id = b.Id,
            CarModelId = b.CarModelId,
            CarModelName = b.CarModel?.Name,
            CarGenerationId = b.CarGenerationId,
            CarGenerationName = b.CarGeneration?.Name,
            Code = b.Code,
            BodyTypeName = b.BodyTypeName,
            YearFrom = b.YearFrom,
            YearTo = b.YearTo,
            DisplayOrder = b.DisplayOrder,
            IsActive = b.IsActive,
            CreatedAt = b.CreatedAt,
            UpdatedAt = b.UpdatedAt,
            NameTranslations = translations.TryGetValue(b.Id, out var t) ? t : new()
        }).ToList();
        return ServiceResult<List<AdminBodyCodeDto>>.Success(items, _localizer["Catalog.BodyCodesLoaded"]);
    }

    public async Task<ServiceResult<AdminBodyCodeDto>> CreateBodyCodeAsync(SaveCatalogItemRequest request, CancellationToken ct = default)
    {
        var errors = new List<string>();
        var code = (request.Code ?? request.Name)?.Trim();
        if (string.IsNullOrWhiteSpace(code)) errors.Add(_localizer["Catalog.CodeRequired"]);
        if (request.CarModelId is null || request.CarModelId <= 0) errors.Add(_localizer["Catalog.CarModelNotFound"]);
        else if (!await _unitOfWork.Repository<CarModel>().Query().AnyAsync(m => m.Id == request.CarModelId.Value, ct))
            errors.Add(_localizer["Catalog.CarModelNotFound"]);
        if (errors.Count > 0) return ServiceResult<AdminBodyCodeDto>.Failure(errors);

        var modelId = request.CarModelId!.Value;
        if (await _unitOfWork.Repository<BodyCode>().Query().AnyAsync(b => b.CarModelId == modelId && b.Code == code, ct))
            return ServiceResult<AdminBodyCodeDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        var entity = new BodyCode
        {
            CarModelId = modelId,
            CarGenerationId = request.CarGenerationId,
            Code = code!,
            BodyTypeName = request.BodyTypeName,
            YearFrom = request.YearFrom,
            YearTo = request.YearTo,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };
        await _unitOfWork.Repository<BodyCode>().AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await UpsertNameTranslationsAsync(nameof(BodyCode), entity.Id, request.NameTranslations, ct);
        return await LoadBodyCodeAsync(entity.Id, ct);
    }

    public async Task<ServiceResult<AdminBodyCodeDto>> UpdateBodyCodeAsync(int id, SaveCatalogItemRequest request, CancellationToken ct = default)
    {
        var entity = await _unitOfWork.Repository<BodyCode>().Query().FirstOrDefaultAsync(b => b.Id == id, ct);
        if (entity is null) return ServiceResult<AdminBodyCodeDto>.Failure(_localizer["Catalog.BodyCodeNotFound"]);
        var code = (request.Code ?? request.Name)?.Trim();
        if (string.IsNullOrWhiteSpace(code)) return ServiceResult<AdminBodyCodeDto>.Failure(_localizer["Catalog.CodeRequired"]);
        var modelId = request.CarModelId ?? entity.CarModelId;
        if (!await _unitOfWork.Repository<CarModel>().Query().AnyAsync(m => m.Id == modelId, ct))
            return ServiceResult<AdminBodyCodeDto>.Failure(_localizer["Catalog.CarModelNotFound"]);
        if (await _unitOfWork.Repository<BodyCode>().Query().AnyAsync(b => b.Id != id && b.CarModelId == modelId && b.Code == code, ct))
            return ServiceResult<AdminBodyCodeDto>.Failure(_localizer["Catalog.DuplicateItem"]);

        entity.CarModelId = modelId;
        entity.CarGenerationId = request.CarGenerationId;
        entity.Code = code!;
        entity.BodyTypeName = request.BodyTypeName;
        entity.YearFrom = request.YearFrom;
        entity.YearTo = request.YearTo;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<BodyCode>().Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        await UpsertNameTranslationsAsync(nameof(BodyCode), entity.Id, request.NameTranslations, ct);
        return await LoadBodyCodeAsync(entity.Id, ct);
    }

    public async Task<ServiceResult<AdminBodyCodeDto>> SetBodyCodeStatusAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var entity = await _unitOfWork.Repository<BodyCode>().Query().FirstOrDefaultAsync(b => b.Id == id, ct);
        if (entity is null) return ServiceResult<AdminBodyCodeDto>.Failure(_localizer["Catalog.BodyCodeNotFound"]);
        entity.IsActive = isActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Repository<BodyCode>().Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return await LoadBodyCodeAsync(entity.Id, ct);
    }

    private async Task<ServiceResult<AdminBodyCodeDto>> LoadBodyCodeAsync(int id, CancellationToken ct)
    {
        var e = await _unitOfWork.Repository<BodyCode>().Query().AsNoTracking()
            .Include(x => x.CarModel).Include(x => x.CarGeneration).FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return ServiceResult<AdminBodyCodeDto>.Failure(_localizer["Catalog.BodyCodeNotFound"]);
        var translations = await GetNameTranslationsAsync(nameof(BodyCode), new[] { id }, ct);
        return ServiceResult<AdminBodyCodeDto>.Success(new AdminBodyCodeDto
        {
            Id = e.Id,
            CarModelId = e.CarModelId,
            CarModelName = e.CarModel?.Name,
            CarGenerationId = e.CarGenerationId,
            CarGenerationName = e.CarGeneration?.Name,
            Code = e.Code,
            BodyTypeName = e.BodyTypeName,
            YearFrom = e.YearFrom,
            YearTo = e.YearTo,
            DisplayOrder = e.DisplayOrder,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            NameTranslations = translations.TryGetValue(id, out var t) ? t : new()
        }, _localizer["Catalog.BodyCodesLoaded"]);
    }

    // ------------------------- Shared helpers -------------------------

    private List<string> ValidateCommon(SaveCatalogItemRequest request)
    {
        var errors = new List<string>();
        var az = request.NameTranslations is not null && request.NameTranslations.TryGetValue("az", out var azValue)
            ? azValue?.Trim() : null;
        if (string.IsNullOrWhiteSpace(az) && string.IsNullOrWhiteSpace(request.Name))
            errors.Add(_localizer["Catalog.AzNameRequired"]);
        return errors;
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

    private static decimal? ToDecimal(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var v)) return v;
        return null;
    }

    private async Task<Dictionary<int, Dictionary<string, string>>> GetNameTranslationsAsync(
        string entityName, IReadOnlyCollection<int> entityIds, CancellationToken ct)
    {
        if (entityIds.Count == 0) return new();
        var translations = await _unitOfWork.Repository<EntityTranslation>().Query().AsNoTracking()
            .Include(t => t.Language)
            .Where(t => t.IsActive && t.EntityName == entityName && t.FieldName == "Name" && entityIds.Contains(t.EntityId))
            .ToListAsync(ct);
        return translations
            .Where(t => !string.IsNullOrWhiteSpace(t.Language?.Code))
            .GroupBy(t => t.EntityId)
            .ToDictionary(g => g.Key, g => g.GroupBy(x => x.Language.Code)
                .ToDictionary(gg => gg.Key, gg => gg.First().Value));
    }

    private async Task UpsertNameTranslationsAsync(
        string entityName, int entityId, Dictionary<string, string>? translations, CancellationToken ct)
    {
        if (translations is null || translations.Count == 0) return;
        var languages = await _unitOfWork.Repository<Language>().Query().AsNoTracking()
            .Where(l => l.IsActive).ToListAsync(ct);
        var byCode = languages.ToDictionary(l => l.Code.ToLowerInvariant(), l => l);

        foreach (var pair in translations)
        {
            var code = pair.Key?.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(code) || !SupportedLanguageCodes.Contains(code)) continue;
            if (!byCode.TryGetValue(code, out var lang)) continue;
            var value = pair.Value?.Trim();
            if (string.IsNullOrWhiteSpace(value)) continue;
            var existing = await _unitOfWork.Repository<EntityTranslation>().Query()
                .FirstOrDefaultAsync(t => t.EntityName == entityName && t.EntityId == entityId
                    && t.FieldName == "Name" && t.LanguageId == lang.Id, ct);
            if (existing is null)
            {
                await _unitOfWork.Repository<EntityTranslation>().AddAsync(new EntityTranslation
                {
                    EntityName = entityName,
                    EntityId = entityId,
                    FieldName = "Name",
                    LanguageId = lang.Id,
                    Value = value,
                    IsActive = true
                }, ct);
            }
            else
            {
                existing.Value = value;
                existing.IsActive = true;
                existing.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.Repository<EntityTranslation>().Update(existing);
            }
        }
        await _unitOfWork.SaveChangesAsync(ct);
    }
}
