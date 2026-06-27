using AutoParts.Business.Features.Localization.Dtos;
using AutoParts.Core.Entities.Localization;

namespace AutoParts.Business.Features.Localization.Mappings;

public static class LocalizationMappingExtensions
{
    public static EntityTranslationDto ToDto(this EntityTranslation entity)
    {
        return new EntityTranslationDto
        {
            Id = entity.Id,
            EntityName = entity.EntityName,
            EntityId = entity.EntityId,
            FieldName = entity.FieldName,
            LanguageId = entity.LanguageId,
            LanguageCode = entity.Language?.Code,
            Value = entity.Value
        };
    }

    public static StaticContentDto ToDto(this StaticContent entity)
    {
        return new StaticContentDto
        {
            Id = entity.Id,
            Code = entity.Code,
            DefaultTitle = entity.Title,
            DefaultBody = entity.Body,
            IsActive = entity.IsPublished
        };
    }

    public static StaticContentTranslationDto ToDto(this StaticContentTranslation entity)
    {
        return new StaticContentTranslationDto
        {
            Id = entity.Id,
            StaticContentId = entity.StaticContentId,
            LanguageId = entity.LanguageId,
            LanguageCode = entity.Language?.Code,
            Title = entity.Title,
            Body = entity.Body
        };
    }

    public static SeoMetadataDto ToDto(this SeoMetadata entity)
    {
        return new SeoMetadataDto
        {
            Id = entity.Id,
            PageCode = entity.PageCode,
            LanguageId = entity.LanguageId,
            LanguageCode = entity.Language?.Code,
            EntityName = entity.EntityName,
            EntityId = entity.EntityId,
            MetaTitle = entity.Title,
            MetaDescription = entity.Description,
            MetaKeywords = entity.Keywords,
            OgTitle = entity.OgTitle,
            OgDescription = entity.OgDescription,
            OgImageUrl = entity.OgImageUrl,
            CanonicalUrl = null
        };
    }

    public static EntityTranslation ToEntity(this SaveEntityTranslationRequest request)
    {
        return new EntityTranslation
        {
            EntityName = request.EntityName.Trim(),
            EntityId = request.EntityId,
            FieldName = request.FieldName.Trim(),
            LanguageId = request.LanguageId,
            Value = request.Value.Trim(),
            IsActive = true
        };
    }

    public static void ApplyUpdate(this EntityTranslation entity, SaveEntityTranslationRequest request)
    {
        entity.EntityName = request.EntityName.Trim();
        entity.EntityId = request.EntityId;
        entity.FieldName = request.FieldName.Trim();
        entity.LanguageId = request.LanguageId;
        entity.Value = request.Value.Trim();
        entity.IsActive = true;
        entity.UpdatedAt = DateTime.UtcNow;
    }

    public static StaticContentTranslation ToEntity(this SaveStaticContentTranslationRequest request)
    {
        return new StaticContentTranslation
        {
            StaticContentId = request.StaticContentId,
            LanguageId = request.LanguageId,
            Title = request.Title?.Trim() ?? string.Empty,
            Body = request.Body?.Trim(),
            IsPublished = true
        };
    }

    public static void ApplyUpdate(this StaticContentTranslation entity, SaveStaticContentTranslationRequest request)
    {
        entity.StaticContentId = request.StaticContentId;
        entity.LanguageId = request.LanguageId;
        entity.Title = request.Title?.Trim() ?? string.Empty;
        entity.Body = request.Body?.Trim();
        entity.IsPublished = true;
        entity.UpdatedAt = DateTime.UtcNow;
    }

    public static SeoMetadata ToEntity(this SaveSeoMetadataRequest request)
    {
        return new SeoMetadata
        {
            PageCode = request.PageCode.Trim(),
            LanguageId = request.LanguageId,
            EntityName = string.IsNullOrWhiteSpace(request.EntityName) ? null : request.EntityName.Trim(),
            EntityId = request.EntityId,
            Title = request.MetaTitle?.Trim(),
            Description = request.MetaDescription?.Trim(),
            Keywords = request.MetaKeywords?.Trim(),
            OgTitle = request.OgTitle?.Trim(),
            OgDescription = request.OgDescription?.Trim(),
            OgImageUrl = request.OgImageUrl?.Trim(),
            IsActive = true
        };
    }

    public static void ApplyUpdate(this SeoMetadata entity, SaveSeoMetadataRequest request)
    {
        entity.PageCode = request.PageCode.Trim();
        entity.LanguageId = request.LanguageId;
        entity.EntityName = string.IsNullOrWhiteSpace(request.EntityName) ? null : request.EntityName.Trim();
        entity.EntityId = request.EntityId;
        entity.Title = request.MetaTitle?.Trim();
        entity.Description = request.MetaDescription?.Trim();
        entity.Keywords = request.MetaKeywords?.Trim();
        entity.OgTitle = request.OgTitle?.Trim();
        entity.OgDescription = request.OgDescription?.Trim();
        entity.OgImageUrl = request.OgImageUrl?.Trim();
        entity.IsActive = true;
        entity.UpdatedAt = DateTime.UtcNow;
    }
}
