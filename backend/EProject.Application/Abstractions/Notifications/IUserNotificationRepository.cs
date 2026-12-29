using EProject.Domain.Entities;

namespace EProject.Application.Abstractions.Notifications;

public interface IUserNotificationRepository
{
    Task<IReadOnlyList<UserNotification>> GetByUserIdAsync(int userId, int take = 30, CancellationToken ct = default);
    Task<int> CountUnreadByUserIdAsync(int userId, CancellationToken ct = default);
    Task<UserNotification?> GetByIdForUserAsync(int id, int userId, CancellationToken ct = default);
    Task MarkAllAsReadAsync(int userId, CancellationToken ct = default);
    Task AddAsync(UserNotification notification, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
