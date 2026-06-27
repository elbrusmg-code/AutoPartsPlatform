using AutoParts.Core.Entities.Localization;
using AutoParts.Data.Context;
using AutoParts.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Repositories.Implementations;

public class LocalizationRepository : ILocalizationRepository
{
    private readonly AutoPartsDbContext _context;

    public LocalizationRepository(AutoPartsDbContext context)
    {
        _context = context;
    }

    public async Task<List<EntityTranslation>> GetTranslationsAsync(
        string entityName,
        int entityId,
        int languageId,
        CancellationToken cancellationToken = default)
    {
        return await _context.EntityTranslations
            .AsNoTracking()
            .Where(translation => translation.IsActive &&
                translation.EntityName == entityName &&
                translation.EntityId == entityId &&
                translation.LanguageId == languageId)
            .OrderBy(translation => translation.FieldName)
            .ToListAsync(cancellationToken);
    }

    public async Task<EntityTranslation?> GetTranslationAsync(
        string entityName,
        int entityId,
        string fieldName,
        int languageId,
        CancellationToken cancellationToken = default)
    {
        return await _context.EntityTranslations
            .AsNoTracking()
            .FirstOrDefaultAsync(
                translation => translation.IsActive &&
                    translation.EntityName == entityName &&
                    translation.EntityId == entityId &&
                    translation.FieldName == fieldName &&
                    translation.LanguageId == languageId,
                cancellationToken);
    }

    public async Task<StaticContent?> GetStaticContentByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _context.StaticContents
            .AsNoTracking()
            .Include(content => content.Translations)
            .AsSplitQuery()
            .FirstOrDefaultAsync(content => content.Code == code, cancellationToken);
    }

    public async Task<StaticContentTranslation?> GetStaticContentTranslationAsync(
        int staticContentId,
        int languageId,
        CancellationToken cancellationToken = default)
    {
        return await _context.StaticContentTranslations
            .AsNoTracking()
            .FirstOrDefaultAsync(
                translation => translation.StaticContentId == staticContentId &&
                    translation.LanguageId == languageId &&
                    translation.IsPublished,
                cancellationToken);
    }

    public async Task<SeoMetadata?> GetSeoMetadataAsync(
        string pageCode,
        int? languageId,
        string? entityName = null,
        int? entityId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.SeoMetadata
            .AsNoTracking()
            .FirstOrDefaultAsync(
                metadata => metadata.IsActive &&
                    metadata.PageCode == pageCode &&
                    metadata.LanguageId == languageId &&
                    metadata.EntityName == entityName &&
                    metadata.EntityId == entityId,
                cancellationToken);
    }
}
