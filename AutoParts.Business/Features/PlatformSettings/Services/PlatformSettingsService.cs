using System.Globalization;
using System.Net.Mail;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.PlatformSettings.Dtos;
using AutoParts.Business.Features.PlatformSettings.Interfaces;
using AutoParts.Core.Entities.Admin;
using AutoParts.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.PlatformSettings.Services;

public class PlatformSettingsService(AutoPartsDbContext db) : IPlatformSettingsService
{
    private sealed record Definition(string Key, string? DefaultValue, string Type, string Group, bool IsPublic, string Description, int? MaxLength = null);

    private static readonly Definition[] Definitions =
    [
        new("site.name", "AutoParts", "String", "General", true, "Public platform name.", 80),
        new("site.description", "Avtomobil ehtiyat hissələri platforması", "String", "General", true, "Public platform description.", 300),
        new("contact.supportEmail", "support@autoparts.local", "String", "PublicContact", true, "Public support email.", 254),
        new("contact.phone", null, "String", "PublicContact", true, "Public support phone.", 50),
        new("contact.whatsapp", null, "String", "PublicContact", true, "Public WhatsApp URL.", 500),
        new("contact.address", "Bakı, Azərbaycan", "String", "PublicContact", true, "Public contact address.", 200),
        new("contact.workingHours", "Hər gün 09:00–18:00", "String", "PublicContact", true, "Public working hours.", 120),
        new("publicBanner.enabled", "false", "Boolean", "Banner", true, "Show the public site notification banner."),
        new("publicBanner.title", null, "String", "Banner", true, "Public banner title.", 120),
        new("publicBanner.message", null, "String", "Banner", true, "Public banner message.", 500),
        new("publicBanner.severity", "info", "String", "Banner", true, "Public banner severity: info, warning or danger.", 20),
        new("publicBanner.linkLabel", null, "String", "Banner", true, "Public banner link label.", 80),
        new("publicBanner.linkUrl", null, "String", "Banner", true, "Public banner link URL.", 500),
        new("marketplace.listingApprovalRequired", "true", "Boolean", "Marketplace", false, "Require admin approval for listings."),
        new("marketplace.sellerApprovalRequired", "true", "Boolean", "Marketplace", false, "Require admin approval for seller profiles."),
        new("promotions.homepagePromotedFeedEnabled", "true", "Boolean", "Promotions", true, "Enable promoted cards on the public homepage."),
        new("promotions.maxHomepagePromotedCards", "4", "Number", "Promotions", true, "Maximum promoted homepage cards.")
    ];

    private static readonly Dictionary<string, Definition> ByKey = Definitions.ToDictionary(x => x.Key, StringComparer.Ordinal);
    private static readonly string[] SecretFragments = ["apikey", "secret", "token", "password", "connectionstring"];

    public async Task EnsureDefaultsAsync(CancellationToken cancellationToken = default)
    {
        var existing = await db.SystemSettings.AsNoTracking().Select(x => x.Key).ToListAsync(cancellationToken);
        var existingSet = existing.ToHashSet(StringComparer.Ordinal);
        var missing = Definitions.Where(x => !existingSet.Contains(x.Key)).Select(x => new SystemSetting
        {
            Key = x.Key, Value = x.DefaultValue, ValueType = x.Type, GroupName = x.Group,
            IsPublic = x.IsPublic, IsEditable = true, Description = x.Description
        }).ToList();
        if (missing.Count == 0) return;
        db.SystemSettings.AddRange(missing);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<ServiceResult<AdminPlatformSettingsDto>> GetAdminAsync(CancellationToken cancellationToken = default)
    {
        var settings = await LoadAllowedAsync(false, cancellationToken);
        return ServiceResult<AdminPlatformSettingsDto>.Success(ToAdminDto(settings), "Platform settings loaded.");
    }

    public async Task<ServiceResult<AdminPlatformSettingsDto>> UpdateAsync(UpdatePlatformSettingsRequest request, int adminUserId, CancellationToken cancellationToken = default)
    {
        if (request?.Settings is null || request.Settings.Count == 0 || adminUserId <= 0)
            return ServiceResult<AdminPlatformSettingsDto>.Failure("Yenilənəcək ayar göndərilməyib.");
        var duplicate = request.Settings.GroupBy(x => x.Key, StringComparer.Ordinal).FirstOrDefault(x => x.Count() > 1);
        if (duplicate is not null) return ServiceResult<AdminPlatformSettingsDto>.Failure($"Təkrar ayar açarı: {duplicate.Key}");

        foreach (var item in request.Settings)
        {
            var normalizedKey = NormalizeForSecurity(item.Key);
            if (SecretFragments.Any(normalizedKey.Contains))
                return ServiceResult<AdminPlatformSettingsDto>.Failure("Məxfi məlumat ayar sistemində saxlanıla bilməz.");
            if (!ByKey.TryGetValue(item.Key, out var definition))
                return ServiceResult<AdminPlatformSettingsDto>.Failure($"Naməlum ayar açarı: {item.Key}");
            var error = Validate(definition, item.Value);
            if (error is not null) return ServiceResult<AdminPlatformSettingsDto>.Failure(error);
        }

        var keys = request.Settings.Select(x => x.Key).ToList();
        var entities = await db.SystemSettings.Where(x => keys.Contains(x.Key) && x.IsEditable).ToListAsync(cancellationToken);
        if (entities.Count != keys.Count) return ServiceResult<AdminPlatformSettingsDto>.Failure("Ayar tapılmadı və ya redaktə edilə bilməz.");
        var values = request.Settings.ToDictionary(x => x.Key, x => NormalizeValue(x.Value), StringComparer.Ordinal);
        foreach (var entity in entities)
        {
            entity.Value = values[entity.Key];
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedByUserId = adminUserId;
        }
        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult<AdminPlatformSettingsDto>.Success(ToAdminDto(await LoadAllowedAsync(false, cancellationToken)), "Platform settings updated.");
    }

    public async Task<ServiceResult<PublicPlatformSettingsDto>> GetPublicAsync(CancellationToken cancellationToken = default)
    {
        var values = (await LoadAllowedAsync(true, cancellationToken)).ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
        string? Get(string key) => values.GetValueOrDefault(key);
        bool Bool(string key, bool fallback = false) => bool.TryParse(Get(key), out var value) ? value : fallback;
        int Number(string key, int fallback) => int.TryParse(Get(key), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : fallback;
        var dto = new PublicPlatformSettingsDto
        {
            Site = new() { Name = Get("site.name") ?? "AutoParts", Description = Get("site.description") ?? string.Empty },
            Contact = new() { SupportEmail = Get("contact.supportEmail"), Phone = Get("contact.phone"), Whatsapp = Get("contact.whatsapp"), Address = Get("contact.address"), WorkingHours = Get("contact.workingHours") },
            Banner = new() { Enabled = Bool("publicBanner.enabled"), Title = Get("publicBanner.title"), Message = Get("publicBanner.message"), Severity = Get("publicBanner.severity") ?? "info", LinkLabel = Get("publicBanner.linkLabel"), LinkUrl = Get("publicBanner.linkUrl") },
            Promotions = new() { HomepagePromotedFeedEnabled = Bool("promotions.homepagePromotedFeedEnabled", true), MaxHomepagePromotedCards = Number("promotions.maxHomepagePromotedCards", 4) }
        };
        return ServiceResult<PublicPlatformSettingsDto>.Success(dto, "Public platform settings loaded.");
    }

    private Task<List<SystemSetting>> LoadAllowedAsync(bool publicOnly, CancellationToken ct)
    {
        var keys = Definitions.Where(x => !publicOnly || x.IsPublic).Select(x => x.Key).ToList();
        return db.SystemSettings.AsNoTracking().Where(x => keys.Contains(x.Key) && (!publicOnly || x.IsPublic)).OrderBy(x => x.GroupName).ThenBy(x => x.Key).ToListAsync(ct);
    }

    private static AdminPlatformSettingsDto ToAdminDto(IEnumerable<SystemSetting> settings) => new()
    {
        Groups = settings.GroupBy(x => x.GroupName ?? "General").Select(group => new AdminPlatformSettingGroupDto
        {
            Group = group.Key,
            Settings = group.Select(x => new AdminPlatformSettingItemDto { Key = x.Key, Value = x.Value, ValueType = x.ValueType, Group = x.GroupName ?? "General", IsPublic = x.IsPublic, Description = x.Description, UpdatedAt = x.UpdatedAt }).ToList()
        }).ToList()
    };

    private static string? Validate(Definition definition, string? rawValue)
    {
        var value = NormalizeValue(rawValue);
        if (definition.MaxLength.HasValue && value?.Length > definition.MaxLength) return $"{definition.Key} maksimum {definition.MaxLength} simvol ola bilər.";
        if (definition.Type == "Boolean" && !bool.TryParse(value, out _)) return $"{definition.Key} boolean olmalıdır.";
        if (definition.Type == "Number" && !int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)) return $"{definition.Key} tam ədəd olmalıdır.";
        if (definition.Key == "promotions.maxHomepagePromotedCards" && int.TryParse(value, out var count) && count is < 1 or > 12) return "Ana səhifə kart sayı 1–12 aralığında olmalıdır.";
        if (definition.Key == "contact.supportEmail" && value is not null) { try { _ = new MailAddress(value); } catch { return "Dəstək emaili düzgün formatda deyil."; } }
        if ((definition.Key == "contact.whatsapp" || definition.Key == "publicBanner.linkUrl") && value is not null && !IsSafeUrl(value)) return $"{definition.Key} düzgün HTTP(S) və ya daxili URL olmalıdır.";
        if (definition.Key == "publicBanner.severity" && value is not ("info" or "warning" or "danger")) return "Bildiriş səviyyəsi info, warning və ya danger olmalıdır.";
        return null;
    }

    private static bool IsSafeUrl(string value) => value.StartsWith('/') || (Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https");
    private static string NormalizeForSecurity(string value) => new(value.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
    private static string? NormalizeValue(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
