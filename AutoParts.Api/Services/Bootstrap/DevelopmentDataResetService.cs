using AutoParts.Api.Common.Options;
using AutoParts.Core.Entities.Admin;
using AutoParts.Core.Entities.Identity;
using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Messaging;
using AutoParts.Core.Entities.Notifications;
using AutoParts.Core.Entities.Payments;
using AutoParts.Core.Entities.Promotions;
using AutoParts.Core.Entities.Requests;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Enums;
using AutoParts.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AutoParts.Api.Services.Bootstrap;

public class DevelopmentDataResetService : IDevelopmentDataResetService
{
    private readonly SeedOptions _options;
    private readonly IWebHostEnvironment _environment;
    private readonly AutoPartsDbContext _context;
    private readonly ILogger<DevelopmentDataResetService> _logger;

    public DevelopmentDataResetService(
        IOptions<SeedOptions> options,
        IWebHostEnvironment environment,
        AutoPartsDbContext context,
        ILogger<DevelopmentDataResetService> logger)
    {
        _options = options.Value;
        _environment = environment;
        _context = context;
        _logger = logger;
    }

    public async Task ResetUserGeneratedDataAsync(CancellationToken cancellationToken = default)
    {
        if (!_environment.IsDevelopment())
        {
            if (_options.ResetUserGeneratedDataOnStartup)
                _logger.LogWarning("Development data reset was requested but skipped outside Development environment.");
            else
                _logger.LogInformation("Development data reset skipped outside Development environment.");

            return;
        }

        if (!_options.ResetUserGeneratedDataOnStartup)
        {
            _logger.LogInformation("Development data reset is disabled.");
            return;
        }

        if (_options.EnableDemoSeed)
        {
            _logger.LogWarning(
                "Development data reset is enabled while demo seed is also enabled. Reset will run first; demo seed may add sample data afterward.");
        }

        _logger.LogWarning("Development data reset started. User-generated marketplace data will be hard-deleted.");

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        var counts = new List<(string Entity, int Count)>();

        try
        {
            counts.Add(("MessageAttachments", await DeleteAsync(_context.MessageAttachments, cancellationToken)));
            counts.Add(("Messages", await DeleteAsync(_context.Messages, cancellationToken)));
            counts.Add(("ConversationParticipants", await DeleteAsync(_context.ConversationParticipants, cancellationToken)));
            counts.Add(("Conversations", await DeleteAsync(_context.Conversations, cancellationToken)));
            counts.Add(("UserNotifications", await DeleteAsync(_context.UserNotifications, cancellationToken)));

            counts.Add(("ReportStatusHistories", await DeleteAsync(_context.ReportStatusHistories, cancellationToken)));
            counts.Add(("Reports", await DeleteAsync(_context.Reports, cancellationToken)));

            counts.Add(("PaymentTransactions", await DeleteAsync(_context.PaymentTransactions, cancellationToken)));
            counts.Add(("ListingPromotions", await DeleteAsync(_context.ListingPromotions, cancellationToken)));
            counts.Add(("AdCampaigns", await DeleteAsync(_context.AdCampaigns, cancellationToken)));
            counts.Add(("SellerSubscriptions", await DeleteAsync(_context.SellerSubscriptions, cancellationToken)));

            counts.Add(("SellerOfferImages", await DeleteAsync(_context.SellerOfferImages, cancellationToken)));
            counts.Add(("SellerOffers", await DeleteAsync(_context.SellerOffers, cancellationToken)));
            counts.Add(("PartRequestImages", await DeleteAsync(_context.PartRequestImages, cancellationToken)));
            counts.Add(("PartRequestStatusHistories", await DeleteAsync(_context.PartRequestStatusHistories, cancellationToken)));
            counts.Add(("PartRequests", await DeleteAsync(_context.PartRequests, cancellationToken)));

            counts.Add(("ListingFavorites", await DeleteAsync(_context.ListingFavorites, cancellationToken)));
            counts.Add(("ListingViews", await DeleteAsync(_context.ListingViews, cancellationToken)));
            counts.Add(("ListingStatusHistories", await DeleteAsync(_context.ListingStatusHistories, cancellationToken)));
            counts.Add(("ListingContacts", await DeleteAsync(_context.ListingContacts, cancellationToken)));
            counts.Add(("ListingImages", await DeleteAsync(_context.ListingImages, cancellationToken)));
            counts.Add(("Listings", await DeleteAsync(_context.Listings, cancellationToken)));

            counts.Add(("SellerWorkingHours", await DeleteAsync(_context.SellerWorkingHours, cancellationToken)));
            counts.Add(("SellerBranches", await DeleteAsync(_context.SellerBranches, cancellationToken)));
            counts.Add(("SellerBrands", await DeleteAsync(_context.SellerBrands, cancellationToken)));
            counts.Add(("SellerProfileStatusHistories", await DeleteAsync(_context.SellerProfileStatusHistories, cancellationToken)));
            counts.Add(("SellerProfiles", await DeleteAsync(_context.SellerProfiles, cancellationToken)));

            counts.Add(("RefreshTokens", await DeleteAsync(_context.RefreshTokens, cancellationToken)));
            counts.Add(("UserOtpCodes", await DeleteAsync(_context.UserOtpCodes, cancellationToken)));
            counts.Add(("UserLoginProviders", await DeleteForNonAdminUsersAsync(_context.UserLoginProviders, cancellationToken)));
            counts.Add(("UserActivityLogs", await DeleteForNonAdminUsersAsync(_context.UserActivityLogs, cancellationToken)));
            counts.Add(("AdminActionLogs", await DeleteAsync(_context.AdminActionLogs, cancellationToken)));
            counts.Add(("AuditLogs", await DeleteAsync(_context.AuditLogs, cancellationToken)));
            counts.Add(("NonAdminUsers", await _context.AppUsers
                .IgnoreQueryFilters()
                .Where(user => user.Role != UserRoleType.Admin && user.Role != UserRoleType.SuperAdmin)
                .ExecuteDeleteAsync(cancellationToken)));

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }

        foreach (var (entity, count) in counts)
            _logger.LogWarning("Development data reset deleted {Count} {Entity}.", count, entity);

        _logger.LogWarning(
            "Development data reset completed. Catalog, lookup/configuration data, and admin users were preserved. Set SeedOptions:ResetUserGeneratedDataOnStartup=false before the next run.");
    }

    private static Task<int> DeleteAsync<TEntity>(
        DbSet<TEntity> set,
        CancellationToken cancellationToken)
        where TEntity : class
    {
        return set.IgnoreQueryFilters().ExecuteDeleteAsync(cancellationToken);
    }

    private Task<int> DeleteForNonAdminUsersAsync(
        DbSet<UserLoginProvider> set,
        CancellationToken cancellationToken)
    {
        return set
            .IgnoreQueryFilters()
            .Where(item => _context.AppUsers
                .IgnoreQueryFilters()
                .Where(user => user.Role != UserRoleType.Admin && user.Role != UserRoleType.SuperAdmin)
                .Select(user => user.Id)
                .Contains(item.AppUserId))
            .ExecuteDeleteAsync(cancellationToken);
    }

    private Task<int> DeleteForNonAdminUsersAsync(
        DbSet<UserActivityLog> set,
        CancellationToken cancellationToken)
    {
        return set
            .IgnoreQueryFilters()
            .Where(item => item.AppUserId.HasValue &&
                _context.AppUsers
                    .IgnoreQueryFilters()
                    .Where(user => user.Role != UserRoleType.Admin && user.Role != UserRoleType.SuperAdmin)
                    .Select(user => user.Id)
                    .Contains(item.AppUserId.Value))
            .ExecuteDeleteAsync(cancellationToken);
    }
}
