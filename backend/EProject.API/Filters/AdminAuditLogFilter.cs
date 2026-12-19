using System.Security.Claims;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace EProject.API.Filters;

public sealed class AdminAuditLogFilter : IAsyncActionFilter
{
    private static readonly HashSet<string> MutatingMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "POST", "PUT", "PATCH", "DELETE"
    };

    private readonly IServiceScopeFactory _scopeFactory;

    public AdminAuditLogFilter(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executed = await next();

        if (executed.Exception is not null && !executed.ExceptionHandled)
            return;

        var http = context.HttpContext;
        if (!MutatingMethods.Contains(http.Request.Method))
            return;

        if (http.User?.IsInRole("Admin") != true)
            return;

        var path = http.Request.Path.Value ?? string.Empty;
        if (path.Equals("/api/Auth/login", StringComparison.OrdinalIgnoreCase) ||
            path.Equals("/api/Auth/refresh", StringComparison.OrdinalIgnoreCase))
            return;

        try
        {
            var userIdStr = http.User.FindFirstValue(ClaimTypes.NameIdentifier);
            int? adminUserId = int.TryParse(userIdStr, out var parsed) ? parsed : null;
            var adminUsername = http.User.FindFirstValue(ClaimTypes.Name) ?? "admin";
            var actionDisplay = context.ActionDescriptor.DisplayName;
            if (actionDisplay is not null && actionDisplay.Length > 200)
                actionDisplay = actionDisplay[..200];

            await using var scope = _scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            db.AuditLogs.Add(new AuditLog
            {
                AdminUserId = adminUserId,
                AdminUsername = adminUsername.Length > 100 ? adminUsername[..100] : adminUsername,
                Action = http.Request.Method.ToUpperInvariant(),
                Path = path.Length > 300 ? path[..300] : path,
                StatusCode = http.Response.StatusCode,
                IpAddress = http.Connection.RemoteIpAddress?.ToString(),
                Details = actionDisplay,
                CreatedAtUtc = DateTime.UtcNow
            });

            await db.SaveChangesAsync();
        }
        catch
        {
            // Never fail the API response because audit logging encountered an error
        }
    }
}
