using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Notifications.Dtos;

namespace AutoParts.Business.Features.Notifications.Interfaces;

public interface INotificationService
{
    Task<ServiceResult<NotificationDto>> CreateAsync(
        CreateNotificationRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<NotificationDto>>> GetUserNotificationsAsync(
        int userId,
        bool unreadOnly = false,
        int take = 50,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<NotificationCountDto>> GetUnreadCountAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult> MarkAsReadAsync(
        int notificationId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult> MarkAllAsReadAsync(
        int userId,
        CancellationToken cancellationToken = default);
}
