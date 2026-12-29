namespace EProject.Application.Notifications;

public sealed class UserNotificationDto
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? LinkUrl { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class UserNotificationsResponse
{
    public int UnreadCount { get; set; }
    public IReadOnlyList<UserNotificationDto> Items { get; set; } = Array.Empty<UserNotificationDto>();
}
