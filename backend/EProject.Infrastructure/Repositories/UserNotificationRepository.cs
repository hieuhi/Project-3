using EProject.Application.Abstractions.Notifications;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EProject.Infrastructure.Repositories;

public sealed class UserNotificationRepository : IUserNotificationRepository
{
    private readonly AppDbContext _db;

    public UserNotificationRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<UserNotification>> GetByUserIdAsync(
        int userId,
        int take = 30,
        CancellationToken ct = default)
    {
        var limit = Math.Clamp(take, 1, 50);
        return await _db.UserNotifications
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(limit)
            .ToListAsync(ct);
    }

    public Task<int> CountUnreadByUserIdAsync(int userId, CancellationToken ct = default)
        => _db.UserNotifications.CountAsync(x => x.UserId == userId && !x.IsRead, ct);

    public Task<UserNotification?> GetByIdForUserAsync(int id, int userId, CancellationToken ct = default)
        => _db.UserNotifications.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct);

    public async Task MarkAllAsReadAsync(int userId, CancellationToken ct = default)
    {
        var unread = await _db.UserNotifications
            .Where(x => x.UserId == userId && !x.IsRead)
            .ToListAsync(ct);

        if (unread.Count == 0) return;

        foreach (var item in unread)
        {
            item.IsRead = true;
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task AddAsync(UserNotification notification, CancellationToken ct = default)
        => await _db.UserNotifications.AddAsync(notification, ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
