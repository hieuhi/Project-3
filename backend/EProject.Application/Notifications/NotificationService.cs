using EProject.Application.Abstractions.Notifications;

namespace EProject.Application.Notifications;

public sealed class NotificationService
{
    private readonly IUserNotificationRepository _repo;

    public NotificationService(IUserNotificationRepository repo)
    {
        _repo = repo;
    }

    public async Task<UserNotificationsResponse> GetMyNotificationsAsync(
        int userId,
        int take = 30,
        CancellationToken ct = default)
    {
        var items = await _repo.GetByUserIdAsync(userId, take, ct);
        var unreadCount = await _repo.CountUnreadByUserIdAsync(userId, ct);

        return new UserNotificationsResponse
        {
            UnreadCount = unreadCount,
            Items = items.Select(x => new UserNotificationDto
            {
                Id = x.Id,
                Type = x.Type,
                Title = x.Title,
                Message = x.Message,
                LinkUrl = x.LinkUrl,
                IsRead = x.IsRead,
                CreatedAtUtc = x.CreatedAtUtc
            }).ToList()
        };
    }

    public Task<int> GetUnreadCountAsync(int userId, CancellationToken ct = default)
        => _repo.CountUnreadByUserIdAsync(userId, ct);

    public async Task<bool> MarkAsReadAsync(int userId, int id, CancellationToken ct = default)
    {
        var notification = await _repo.GetByIdForUserAsync(id, userId, ct);
        if (notification is null) return false;

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            await _repo.SaveChangesAsync(ct);
        }

        return true;
    }

    public Task MarkAllAsReadAsync(int userId, CancellationToken ct = default)
        => _repo.MarkAllAsReadAsync(userId, ct);
}
