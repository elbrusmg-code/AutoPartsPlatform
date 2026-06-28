using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Notifications.Dtos;
using AutoParts.Business.Features.Notifications.Interfaces;
using AutoParts.Core.Entities.Notifications;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Notifications.Services;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBusinessLocalizer _localizer;

    public NotificationService(
        IUnitOfWork unitOfWork,
        IBusinessLocalizer localizer)
    {
        _unitOfWork = unitOfWork;
        _localizer = localizer;
    }

    public async Task<ServiceResult<NotificationDto>> CreateAsync(
        CreateNotificationRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateCreateRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<NotificationDto>.Failure(validationErrors);

        var notification = new UserNotification
        {
            UserId = request.UserId,
            TypeCode = request.TypeCode.Trim().ToLowerInvariant(),
            Title = request.Title.Trim(),
            Message = request.Message?.Trim(),
            TargetType = request.TargetType?.Trim(),
            TargetId = request.TargetId,
            Url = request.Url?.Trim()
        };

        await _unitOfWork.Repository<UserNotification>().AddAsync(notification, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<NotificationDto>.Success(
            notification.ToDto(),
            _localizer["Notifications.Created"]);
    }

    public async Task<ServiceResult<List<NotificationDto>>> GetUserNotificationsAsync(
        int userId,
        bool unreadOnly = false,
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            return ServiceResult<List<NotificationDto>>.Failure(_localizer["Notifications.NotFound"]);

        take = NormalizeTake(take);

        var query = _unitOfWork.Repository<UserNotification>()
            .Query()
            .AsNoTracking()
            .Where(notification => notification.UserId == userId);

        if (unreadOnly)
            query = query.Where(notification => !notification.IsRead);

        var notifications = await query
            .OrderByDescending(notification => notification.CreatedAt)
            .ThenByDescending(notification => notification.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<NotificationDto>>.Success(
            notifications.Select(notification => notification.ToDto()).ToList(),
            _localizer["Notifications.Loaded"]);
    }

    public async Task<ServiceResult<NotificationCountDto>> GetUnreadCountAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            return ServiceResult<NotificationCountDto>.Failure(_localizer["Notifications.NotFound"]);

        var count = await _unitOfWork.Repository<UserNotification>()
            .Query()
            .AsNoTracking()
            .CountAsync(
                notification => notification.UserId == userId && !notification.IsRead,
                cancellationToken);

        return ServiceResult<NotificationCountDto>.Success(
            new NotificationCountDto { UnreadCount = count },
            _localizer["Notifications.CountLoaded"]);
    }

    public async Task<ServiceResult> MarkAsReadAsync(
        int notificationId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (notificationId <= 0 || userId <= 0)
            return ServiceResult.Failure(_localizer["Notifications.NotFound"]);

        var notification = await _unitOfWork.Repository<UserNotification>()
            .FirstOrDefaultAsync(
                item => item.Id == notificationId && item.UserId == userId,
                cancellationToken);

        if (notification is null)
            return ServiceResult.Failure(_localizer["Notifications.NotFound"]);

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;

            _unitOfWork.Repository<UserNotification>().Update(notification);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return ServiceResult.Success(_localizer["Notifications.MarkedRead"]);
    }

    public async Task<ServiceResult> MarkAllAsReadAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            return ServiceResult.Failure(_localizer["Notifications.NotFound"]);

        var notifications = await _unitOfWork.Repository<UserNotification>()
            .Query()
            .Where(notification => notification.UserId == userId && !notification.IsRead)
            .ToListAsync(cancellationToken);

        if (notifications.Count > 0)
        {
            var now = DateTime.UtcNow;
            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = now;
            }

            _unitOfWork.Repository<UserNotification>().UpdateRange(notifications);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return ServiceResult.Success(_localizer["Notifications.AllMarkedRead"]);
    }

    private List<string> ValidateCreateRequest(CreateNotificationRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (request.UserId <= 0)
            errors.Add(_localizer["Common.ValidationFailed"]);

        if (string.IsNullOrWhiteSpace(request.TypeCode))
            errors.Add(_localizer["Common.ValidationFailed"]);

        if (string.IsNullOrWhiteSpace(request.Title))
            errors.Add(_localizer["Common.ValidationFailed"]);

        return errors;
    }

    private static int NormalizeTake(int take)
    {
        if (take < 1)
            return 50;

        return take > 100 ? 100 : take;
    }
}

internal static class NotificationMappingExtensions
{
    public static NotificationDto ToDto(this UserNotification notification)
    {
        return new NotificationDto
        {
            Id = notification.Id,
            TypeCode = notification.TypeCode,
            Title = notification.Title,
            Message = notification.Message,
            TargetType = notification.TargetType,
            TargetId = notification.TargetId,
            Url = notification.Url,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt,
            ReadAt = notification.ReadAt
        };
    }
}
