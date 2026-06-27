using AutoParts.Core.Entities.Localization;

namespace AutoParts.Data.Repositories.Interfaces;

public interface ILocalizationRepository
{
    Task<List<EntityTranslation>> GetTranslationsAsync(
        string entityName,
        int entityId,
        int languageId,
        CancellationToken cancellationToken = default);

    Task<EntityTranslation?> GetTranslationAsync(
        string entityName,
        int entityId,
        string fieldName,
        int languageId,
        CancellationToken cancellationToken = default);

    Task<StaticContent?> GetStaticContentByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<StaticContentTranslation?> GetStaticContentTranslationAsync(
        int staticContentId,
        int languageId,
        CancellationToken cancellationToken = default);

    Task<SeoMetadata?> GetSeoMetadataAsync(
        string pageCode,
        int? languageId,
        string? entityName = null,
        int? entityId = null,
        CancellationToken cancellationToken = default);
}
