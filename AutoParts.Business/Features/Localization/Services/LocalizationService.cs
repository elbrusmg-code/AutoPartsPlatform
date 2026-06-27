using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Localization.Dtos;
using AutoParts.Business.Features.Localization.Interfaces;
using AutoParts.Business.Features.Localization.Mappings;
using AutoParts.Core.Entities.Localization;
using AutoParts.Data.Repositories.Interfaces;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Localization.Services;

public class LocalizationService : ILocalizationService
{
    private readonly ILocalizationRepository _localizationRepository;
    private readonly ICatalogRepository _catalogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBusinessLocalizer _localizer;

    public LocalizationService(
        ILocalizationRepository localizationRepository,
        ICatalogRepository catalogRepository,
        IUnitOfWork unitOfWork,
        IBusinessLocalizer localizer)
    {
        _localizationRepository = localizationRepository;
        _catalogRepository = catalogRepository;
        _unitOfWork = unitOfWork;
        _localizer = localizer;
    }

    public async Task<ServiceResult<List<EntityTranslationDto>>> GetEntityTranslationsAsync(
        string entityName,
        int entityId,
        int languageId,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateEntityTranslationKeyAsync(entityName, entityId, "field", languageId, false, cancellationToken);
        if (validation.Count > 0)
            return ServiceResult<List<EntityTranslationDto>>.Failure(validation);

        var translations = await _localizationRepository.GetTranslationsAsync(
            entityName.Trim(),
            entityId,
            languageId,
            cancellationToken);

        return ServiceResult<List<EntityTranslationDto>>.Success(
            translations.Select(translation => translation.ToDto()).ToList(),
            _localizer["Localization.TranslationsLoaded"]);
    }

    public async Task<ServiceResult<EntityTranslationDto>> GetEntityTranslationAsync(
        string entityName,
        int entityId,
        string fieldName,
        int languageId,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateEntityTranslationKeyAsync(entityName, entityId, fieldName, languageId, true, cancellationToken);
        if (validation.Count > 0)
            return ServiceResult<EntityTranslationDto>.Failure(validation);

        var translation = await _localizationRepository.GetTranslationAsync(
            entityName.Trim(),
            entityId,
            fieldName.Trim(),
            languageId,
            cancellationToken);

        if (translation is null)
            return ServiceResult<EntityTranslationDto>.Failure(_localizer["Localization.TranslationNotFound"]);

        return ServiceResult<EntityTranslationDto>.Success(
            translation.ToDto(),
            _localizer["Localization.TranslationLoaded"]);
    }

    public async Task<ServiceResult<EntityTranslationDto>> SaveEntityTranslationAsync(
        SaveEntityTranslationRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateEntityTranslationRequestAsync(request, cancellationToken);
        if (validation.Count > 0)
            return ServiceResult<EntityTranslationDto>.Failure(validation);

        var entityName = request.EntityName.Trim();
        var fieldName = request.FieldName.Trim();

        var translation = await _unitOfWork.Repository<EntityTranslation>()
            .Query()
            .Include(item => item.Language)
            .FirstOrDefaultAsync(
                item => item.EntityName == entityName &&
                    item.EntityId == request.EntityId &&
                    item.FieldName == fieldName &&
                    item.LanguageId == request.LanguageId,
                cancellationToken);

        if (translation is null)
        {
            translation = request.ToEntity();
            await _unitOfWork.Repository<EntityTranslation>().AddAsync(translation, cancellationToken);
        }
        else
        {
            translation.ApplyUpdate(request);
            _unitOfWork.Repository<EntityTranslation>().Update(translation);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<EntityTranslationDto>.Success(
            translation.ToDto(),
            _localizer["Localization.TranslationSaved"]);
    }

    public async Task<ServiceResult<bool>> DeleteEntityTranslationAsync(
        string entityName,
        int entityId,
        string fieldName,
        int languageId,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateEntityTranslationKeyAsync(entityName, entityId, fieldName, languageId, true, cancellationToken);
        if (validation.Count > 0)
            return ServiceResult<bool>.Failure(validation);

        var normalizedEntityName = entityName.Trim();
        var normalizedFieldName = fieldName.Trim();

        var translation = await _unitOfWork.Repository<EntityTranslation>()
            .Query()
            .FirstOrDefaultAsync(
                item => item.EntityName == normalizedEntityName &&
                    item.EntityId == entityId &&
                    item.FieldName == normalizedFieldName &&
                    item.LanguageId == languageId,
                cancellationToken);

        if (translation is null)
            return ServiceResult<bool>.Failure(_localizer["Localization.TranslationNotFound"]);

        _unitOfWork.Repository<EntityTranslation>().Remove(translation);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Success(true, _localizer["Localization.TranslationDeleted"]);
    }

    public async Task<ServiceResult<StaticContentDto>> GetStaticContentAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
            return ServiceResult<StaticContentDto>.Failure(_localizer["StaticContent.NotFound"]);

        var content = await _localizationRepository.GetStaticContentByCodeAsync(code.Trim(), cancellationToken);
        if (content is null)
            return ServiceResult<StaticContentDto>.Failure(_localizer["StaticContent.NotFound"]);

        return ServiceResult<StaticContentDto>.Success(
            content.ToDto(),
            _localizer["StaticContent.Loaded"]);
    }

    public async Task<ServiceResult<StaticContentTranslationDto>> GetStaticContentTranslationAsync(
        int staticContentId,
        int languageId,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateStaticContentTranslationKeyAsync(staticContentId, languageId, cancellationToken);
        if (validation.Count > 0)
            return ServiceResult<StaticContentTranslationDto>.Failure(validation);

        var translation = await _localizationRepository.GetStaticContentTranslationAsync(
            staticContentId,
            languageId,
            cancellationToken);

        if (translation is null)
            return ServiceResult<StaticContentTranslationDto>.Failure(_localizer["Localization.TranslationNotFound"]);

        return ServiceResult<StaticContentTranslationDto>.Success(
            translation.ToDto(),
            _localizer["StaticContent.TranslationLoaded"]);
    }

    public async Task<ServiceResult<StaticContentTranslationDto>> SaveStaticContentTranslationAsync(
        SaveStaticContentTranslationRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateStaticContentTranslationRequestAsync(request, cancellationToken);
        if (validation.Count > 0)
            return ServiceResult<StaticContentTranslationDto>.Failure(validation);

        var translation = await _unitOfWork.Repository<StaticContentTranslation>()
            .Query()
            .Include(item => item.Language)
            .FirstOrDefaultAsync(
                item => item.StaticContentId == request.StaticContentId &&
                    item.LanguageId == request.LanguageId,
                cancellationToken);

        if (translation is null)
        {
            translation = request.ToEntity();
            await _unitOfWork.Repository<StaticContentTranslation>().AddAsync(translation, cancellationToken);
        }
        else
        {
            translation.ApplyUpdate(request);
            _unitOfWork.Repository<StaticContentTranslation>().Update(translation);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<StaticContentTranslationDto>.Success(
            translation.ToDto(),
            _localizer["StaticContent.TranslationSaved"]);
    }

    public async Task<ServiceResult<SeoMetadataDto>> GetSeoMetadataAsync(
        string pageCode,
        int? languageId,
        string? entityName = null,
        int? entityId = null,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateSeoKeyAsync(pageCode, languageId, cancellationToken);
        if (validation.Count > 0)
            return ServiceResult<SeoMetadataDto>.Failure(validation);

        var metadata = await _localizationRepository.GetSeoMetadataAsync(
            pageCode.Trim(),
            languageId,
            NormalizeNullable(entityName),
            entityId,
            cancellationToken);

        if (metadata is null)
            return ServiceResult<SeoMetadataDto>.Failure(_localizer["Seo.NotFound"]);

        return ServiceResult<SeoMetadataDto>.Success(
            metadata.ToDto(),
            _localizer["Seo.Loaded"]);
    }

    public async Task<ServiceResult<SeoMetadataDto>> SaveSeoMetadataAsync(
        SaveSeoMetadataRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateSeoRequestAsync(request, cancellationToken);
        if (validation.Count > 0)
            return ServiceResult<SeoMetadataDto>.Failure(validation);

        var pageCode = request.PageCode.Trim();
        var entityName = NormalizeNullable(request.EntityName);

        var metadata = await _unitOfWork.Repository<SeoMetadata>()
            .Query()
            .Include(item => item.Language)
            .FirstOrDefaultAsync(
                item => item.PageCode == pageCode &&
                    item.LanguageId == request.LanguageId &&
                    item.EntityName == entityName &&
                    item.EntityId == request.EntityId,
                cancellationToken);

        if (metadata is null)
        {
            metadata = request.ToEntity();
            await _unitOfWork.Repository<SeoMetadata>().AddAsync(metadata, cancellationToken);
        }
        else
        {
            metadata.ApplyUpdate(request);
            _unitOfWork.Repository<SeoMetadata>().Update(metadata);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<SeoMetadataDto>.Success(
            metadata.ToDto(),
            _localizer["Seo.Saved"]);
    }

    private async Task<bool> LanguageExistsAsync(int languageId, CancellationToken cancellationToken)
    {
        if (languageId <= 0)
            return false;

        var languages = await _catalogRepository.GetActiveLanguagesAsync(cancellationToken);
        return languages.Any(language => language.Id == languageId);
    }

    private async Task<List<string>> ValidateEntityTranslationRequestAsync(
        SaveEntityTranslationRequest? request,
        CancellationToken cancellationToken)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        return await ValidateEntityTranslationKeyAsync(
            request.EntityName,
            request.EntityId,
            request.FieldName,
            request.LanguageId,
            true,
            cancellationToken);
    }

    private async Task<List<string>> ValidateEntityTranslationKeyAsync(
        string? entityName,
        int entityId,
        string? fieldName,
        int languageId,
        bool requireFieldName,
        CancellationToken cancellationToken)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(entityName))
            errors.Add(_localizer["Localization.EntityNameRequired"]);

        if (entityId <= 0)
            errors.Add(_localizer["Common.ValidationFailed"]);

        if (requireFieldName && string.IsNullOrWhiteSpace(fieldName))
            errors.Add(_localizer["Localization.FieldNameRequired"]);

        if (languageId <= 0 || !await LanguageExistsAsync(languageId, cancellationToken))
            errors.Add(_localizer["Localization.LanguageNotFound"]);

        return errors;
    }

    private async Task<List<string>> ValidateStaticContentTranslationRequestAsync(
        SaveStaticContentTranslationRequest? request,
        CancellationToken cancellationToken)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        return await ValidateStaticContentTranslationKeyAsync(
            request.StaticContentId,
            request.LanguageId,
            cancellationToken);
    }

    private async Task<List<string>> ValidateStaticContentTranslationKeyAsync(
        int staticContentId,
        int languageId,
        CancellationToken cancellationToken)
    {
        var errors = new List<string>();

        if (staticContentId <= 0)
        {
            errors.Add(_localizer["StaticContent.NotFound"]);
        }
        else
        {
            var exists = await _unitOfWork.Repository<StaticContent>()
                .Query()
                .AsNoTracking()
                .AnyAsync(content => content.Id == staticContentId, cancellationToken);

            if (!exists)
                errors.Add(_localizer["StaticContent.NotFound"]);
        }

        if (languageId <= 0 || !await LanguageExistsAsync(languageId, cancellationToken))
            errors.Add(_localizer["Localization.LanguageNotFound"]);

        return errors;
    }

    private async Task<List<string>> ValidateSeoRequestAsync(
        SaveSeoMetadataRequest? request,
        CancellationToken cancellationToken)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        return await ValidateSeoKeyAsync(request.PageCode, request.LanguageId, cancellationToken);
    }

    private async Task<List<string>> ValidateSeoKeyAsync(
        string? pageCode,
        int? languageId,
        CancellationToken cancellationToken)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(pageCode))
            errors.Add(_localizer["Seo.PageCodeRequired"]);

        if (languageId.HasValue && !await LanguageExistsAsync(languageId.Value, cancellationToken))
            errors.Add(_localizer["Localization.LanguageNotFound"]);

        return errors;
    }

    private static string? NormalizeNullable(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
