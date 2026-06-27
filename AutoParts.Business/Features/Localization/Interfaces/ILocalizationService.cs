using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Localization.Dtos;

namespace AutoParts.Business.Features.Localization.Interfaces;

public interface ILocalizationService
{
    Task<ServiceResult<List<EntityTranslationDto>>> GetEntityTranslationsAsync(
        string entityName,
        int entityId,
        int languageId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<EntityTranslationDto>> GetEntityTranslationAsync(
        string entityName,
        int entityId,
        string fieldName,
        int languageId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<EntityTranslationDto>> SaveEntityTranslationAsync(
        SaveEntityTranslationRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> DeleteEntityTranslationAsync(
        string entityName,
        int entityId,
        string fieldName,
        int languageId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<StaticContentDto>> GetStaticContentAsync(
        string code,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<StaticContentTranslationDto>> GetStaticContentTranslationAsync(
        int staticContentId,
        int languageId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<StaticContentTranslationDto>> SaveStaticContentTranslationAsync(
        SaveStaticContentTranslationRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SeoMetadataDto>> GetSeoMetadataAsync(
        string pageCode,
        int? languageId,
        string? entityName = null,
        int? entityId = null,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SeoMetadataDto>> SaveSeoMetadataAsync(
        SaveSeoMetadataRequest request,
        CancellationToken cancellationToken = default);
}
