using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Enums;
using AutoParts.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.PartCodes;

public class PartCodeService(AutoPartsDbContext db) : IPartCodeService
{
    public async Task<PartCodeLookupDto> LookupAsync(string? code, CancellationToken ct)
    {
        var input = code?.Trim() ?? string.Empty; var normalized = PartCodeNormalizer.Normalize(input);
        var result = new PartCodeLookupDto { InputCode = input, NormalizedCode = normalized };
        if (normalized.Length == 0) return result;
        var catalog = await BaseItems().Where(x => x.IsActive && (x.NormalizedPrimaryCode == normalized || x.Aliases.Any(a => a.IsActive && a.NormalizedCode == normalized))).ToListAsync(ct);
        result.CatalogMatches = catalog.Select(Map).ToList();
        var listings = await db.Listings.AsNoTracking().Include(x => x.Currency).Include(x => x.Images).Include(x => x.Fitments).ThenInclude(x => x.Brand)
            .Include(x => x.Fitments).ThenInclude(x => x.CarModel).Include(x => x.Fitments).ThenInclude(x => x.CarGeneration)
            .Include(x => x.Fitments).ThenInclude(x => x.BodyCode).Include(x => x.Fitments).ThenInclude(x => x.EngineCode)
            .Where(x => x.Status == ListingStatus.Approved && ((x.OemCode != null && x.OemCode.ToUpper().Replace(" ", "").Replace("-", "").Replace(".", "").Replace(",", "").Replace("/", "").Contains(normalized)) || (x.AlternativeCode != null && x.AlternativeCode.ToUpper().Replace(" ", "").Replace("-", "").Replace(".", "").Replace(",", "").Replace("/", "").Contains(normalized)))).Take(20).ToListAsync(ct);
        result.MarketplaceMatches = listings.Select(x => new PartCodeMarketplaceMatchDto { Id=x.Id,Title=x.Title,Slug=x.Slug,Price=x.Price,CurrencyCode=x.Currency?.Code,MainImageUrl=x.Images.OrderBy(i=>i.DisplayOrder).Select(i=>i.Url).FirstOrDefault(),OemCode=x.OemCode,AlternativeCode=x.AlternativeCode,MatchType=PartCodeNormalizer.Normalize(x.OemCode).Contains(normalized)?"OEM":"Alternative",Fitments=x.Fitments.Select(f => Map(f)).ToList() }).ToList();
        result.CompatibleVehicles = result.CatalogMatches.SelectMany(x => x.Fitments).Concat(result.MarketplaceMatches.SelectMany(x => x.Fitments)).GroupBy(FitmentKey).Select(x => x.First()).ToList();
        result.AlternativeCodes = result.CatalogMatches.SelectMany(x => x.Aliases).Where(x => x.AliasType != nameof(PartCodeAliasType.SearchKeyword)).Select(x => x.Code).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        result.Status = result.CatalogMatches.Count > 0 && result.MarketplaceMatches.Count > 0 ? "FoundInBoth" : result.CatalogMatches.Count > 0 ? "FoundInCatalog" : result.MarketplaceMatches.Count > 0 ? "FoundInMarketplace" : "NotFound";
        return result;
    }
    public async Task<List<PartCodeItemDto>> ListAsync(string? query, CancellationToken ct) { var q=BaseItems(); if(!string.IsNullOrWhiteSpace(query)){var n=PartCodeNormalizer.Normalize(query);q=q.Where(x=>x.PartName.ToLower().Contains(query.Trim().ToLower())||x.NormalizedPrimaryCode.Contains(n)||x.Aliases.Any(a=>a.NormalizedCode.Contains(n)));} return (await q.OrderByDescending(x=>x.Id).Take(200).ToListAsync(ct)).Select(Map).ToList(); }
    public async Task<PartCodeItemDto?> GetAsync(int id,CancellationToken ct)=>MapNullable(await BaseItems().FirstOrDefaultAsync(x=>x.Id==id,ct));
    public async Task<PartCodeItemDto> CreateAsync(UpsertPartCodeItemRequest r,int uid,CancellationToken ct){var e=new PartCodeCatalogItem();Apply(e,r,uid);db.Add(e);await db.SaveChangesAsync(ct);return (await GetAsync(e.Id,ct))!;}
    public async Task<PartCodeItemDto?> UpdateAsync(int id,UpsertPartCodeItemRequest r,int uid,CancellationToken ct){var e=await db.PartCodeCatalogItems.FindAsync([id],ct);if(e is null)return null;Apply(e,r,uid);await db.SaveChangesAsync(ct);return await GetAsync(id,ct);}
    public async Task<PartCodeItemDto?> ChangeStatusAsync(int id,ChangePartCodeStatusRequest r,int uid,CancellationToken ct){var e=await db.PartCodeCatalogItems.FindAsync([id],ct);if(e is null)return null;e.VerificationStatus=r.VerificationStatus;e.IsActive=r.IsActive;e.UpdatedByUserId=uid;await db.SaveChangesAsync(ct);return await GetAsync(id,ct);}
    public async Task<PartCodeAliasDto?> AddAliasAsync(int id,AddPartCodeAliasRequest r,int uid,CancellationToken ct){if(!await db.PartCodeCatalogItems.AnyAsync(x=>x.Id==id,ct))return null;var e=new PartCodeAlias{PartCodeCatalogItemId=id,Code=r.Code.Trim(),NormalizedCode=PartCodeNormalizer.Normalize(r.Code),AliasType=r.AliasType,CreatedByUserId=uid};db.Add(e);await db.SaveChangesAsync(ct);return new(){Id=e.Id,Code=e.Code,AliasType=e.AliasType.ToString(),IsActive=e.IsActive};}
    public async Task<bool> RemoveAliasAsync(int id,int aid,int uid,CancellationToken ct){var e=await db.PartCodeAliases.FirstOrDefaultAsync(x=>x.Id==aid&&x.PartCodeCatalogItemId==id,ct);if(e is null)return false;e.IsDeleted=true;e.IsActive=false;e.DeletedAt=DateTime.UtcNow;e.DeletedByUserId=uid;await db.SaveChangesAsync(ct);return true;}
    public async Task<PartCodeFitmentDto?> AddFitmentAsync(int id,AddPartCodeFitmentRequest r,int uid,CancellationToken ct)
    {
        if(!await db.PartCodeCatalogItems.AnyAsync(x=>x.Id==id,ct)) return null;
        if(r.YearFrom.HasValue && r.YearTo.HasValue && r.YearFrom > r.YearTo)
            throw new ArgumentException("Başlanğıc ili son ildən böyük ola bilməz.");
        if(r.BrandId is null && r.CarModelId is null && r.CarGenerationId is null && r.BodyCodeId is null && r.EngineCodeId is null && r.YearFrom is null && r.YearTo is null)
            throw new ArgumentException("Tamamilə boş uyğunluq əlavə edilə bilməz.");

        var duplicate = await db.PartCodeFitments.AnyAsync(x => x.PartCodeCatalogItemId == id && x.IsActive &&
            x.BrandId == r.BrandId && x.CarModelId == r.CarModelId && x.CarGenerationId == r.CarGenerationId &&
            x.BodyCodeId == r.BodyCodeId && x.EngineCodeId == r.EngineCodeId && x.YearFrom == r.YearFrom && x.YearTo == r.YearTo, ct);
        if(duplicate) throw new ArgumentException("Bu uyğunluq artıq əlavə edilib.");

        var e=new PartCodeFitment{PartCodeCatalogItemId=id,BrandId=r.BrandId,CarModelId=r.CarModelId,CarGenerationId=r.CarGenerationId,BodyCodeId=r.BodyCodeId,EngineCodeId=r.EngineCodeId,YearFrom=r.YearFrom,YearTo=r.YearTo,Notes=r.Notes?.Trim(),CreatedByUserId=uid};
        db.Add(e);await db.SaveChangesAsync(ct);return (await GetAsync(id,ct))!.Fitments.Single(x=>x.Id==e.Id);
    }
    public async Task<bool> RemoveFitmentAsync(int id,int fid,int uid,CancellationToken ct){var e=await db.PartCodeFitments.FirstOrDefaultAsync(x=>x.Id==fid&&x.PartCodeCatalogItemId==id,ct);if(e is null)return false;e.IsDeleted=true;e.IsActive=false;e.DeletedAt=DateTime.UtcNow;e.DeletedByUserId=uid;await db.SaveChangesAsync(ct);return true;}
    private IQueryable<PartCodeCatalogItem> BaseItems()=>db.PartCodeCatalogItems.AsNoTracking().Include(x=>x.Aliases).Include(x=>x.Fitments).ThenInclude(x=>x.Brand).Include(x=>x.Fitments).ThenInclude(x=>x.CarModel).Include(x=>x.Fitments).ThenInclude(x=>x.CarGeneration).Include(x=>x.Fitments).ThenInclude(x=>x.BodyCode).Include(x=>x.Fitments).ThenInclude(x=>x.EngineCode).AsSplitQuery();
    private static void Apply(PartCodeCatalogItem e,UpsertPartCodeItemRequest r,int uid){var normalized=PartCodeNormalizer.Normalize(r.PrimaryCode);if(normalized.Length==0)throw new ArgumentException("Əsas kod boş ola bilməz.");if(string.IsNullOrWhiteSpace(r.PartName))throw new ArgumentException("Hissə adı boş ola bilməz.");if(r.ConfidenceScore is < 0 or > 100)throw new ArgumentException("Etibar balı 0-100 aralığında olmalıdır.");e.PrimaryCode=r.PrimaryCode.Trim();e.NormalizedPrimaryCode=normalized;e.PartName=r.PartName.Trim();e.BrandName=r.BrandName?.Trim();e.CategoryId=r.CategoryId;e.SubCategoryId=r.SubCategoryId;e.SourceType=r.SourceType;e.VerificationStatus=r.VerificationStatus;e.ConfidenceScore=r.ConfidenceScore;e.Notes=r.Notes?.Trim();e.IsActive=r.IsActive;e.UpdatedByUserId=uid;}
    private static PartCodeItemDto? MapNullable(PartCodeCatalogItem? x)=>x is null?null:Map(x);
    private static PartCodeItemDto Map(PartCodeCatalogItem x)=>new(){Id=x.Id,PrimaryCode=x.PrimaryCode,PartName=x.PartName,BrandName=x.BrandName,CategoryId=x.CategoryId,SubCategoryId=x.SubCategoryId,SourceType=x.SourceType.ToString(),VerificationStatus=x.VerificationStatus.ToString(),ConfidenceScore=x.ConfidenceScore,Notes=x.Notes,IsActive=x.IsActive,Aliases=x.Aliases.Where(a=>a.IsActive).Select(a=>new PartCodeAliasDto{Id=a.Id,Code=a.Code,AliasType=a.AliasType.ToString(),IsActive=a.IsActive}).ToList(),Fitments=x.Fitments.Where(f=>f.IsActive).Select(Map).ToList()};
    private static PartCodeFitmentDto Map(PartCodeFitment f)=>new(){Id=f.Id,BrandId=f.BrandId,BrandName=f.Brand?.Name,CarModelId=f.CarModelId,CarModelName=f.CarModel?.Name,CarGenerationId=f.CarGenerationId,CarGenerationName=f.CarGeneration?.Name,BodyCodeId=f.BodyCodeId,BodyCode=f.BodyCode?.Code,EngineCodeId=f.EngineCodeId,EngineCode=f.EngineCode?.Code,YearFrom=f.YearFrom,YearTo=f.YearTo,Notes=f.Notes,IsActive=f.IsActive};
    private static PartCodeFitmentDto Map(ListingFitment f)=>new(){Id=f.Id,BrandId=f.BrandId,BrandName=f.Brand?.Name,CarModelId=f.CarModelId,CarModelName=f.CarModel?.Name,CarGenerationId=f.CarGenerationId,CarGenerationName=f.CarGeneration?.Name,BodyCodeId=f.BodyCodeId,BodyCode=f.BodyCode?.Code,EngineCodeId=f.EngineCodeId,EngineCode=f.EngineCode?.Code,YearFrom=f.YearFrom,YearTo=f.YearTo,IsActive=true};
    private static string FitmentKey(PartCodeFitmentDto f)=>$"{f.BrandId}:{f.CarModelId}:{f.CarGenerationId}:{f.BodyCodeId}:{f.EngineCodeId}";
}
