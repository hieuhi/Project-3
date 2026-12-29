using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using EProject.Application.Abstractions.Security;
using EProject.Infrastructure.Security;
using EProject.Application.Users;
using EProject.Application.Abstractions.Users;
using EProject.Infrastructure.Repositories;
using EProject.Application.Abstractions.Authentication;
using EProject.Application.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using EProject.Infrastructure.Seeding;
using EProject.Application.Abstractions.Email;
using EProject.Infrastructure.Email;
using System.Security.Claims;
using EProject.API.Controllers;
using EProject.API.Filters;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientWeb", policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? new[] { "http://localhost:5173", "http://localhost:5174" };

        policy
            .WithOrigins(allowedOrigins)
            .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS")
            .WithHeaders("Authorization", "Content-Type", "X-Requested-With")
            .AllowCredentials();
    });
});

// Application services
builder.Services.AddScoped<IPasswordHasher, PasswordHasherService>();
builder.Services.AddScoped<EProject.Application.Abstractions.Security.IHtmlSanitizer, EProject.Infrastructure.Security.HtmlSanitizerService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<RegisterService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<LoginService>();
builder.Services.AddSingleton(new AccountSecurityOptions(
    builder.Configuration["Frontend:ClientUrl"] ?? "http://localhost:5173"));
builder.Services.AddScoped<AccountSecurityService>();
builder.Services.AddScoped<AdminAuditLogFilter>();
builder.Services.AddScoped<EProject.Application.Abstractions.Categories.ICategoryRepository, EProject.Infrastructure.Repositories.CategoryRepository>();
builder.Services.AddScoped<EProject.Application.Categories.CategoryService>();
builder.Services.AddScoped<EProject.Application.Abstractions.HeritageSites.IHeritageSiteRepository, EProject.Infrastructure.Repositories.HeritageSiteRepository>();
builder.Services.AddScoped<EProject.Application.HeritageSites.HeritageSiteService>();
builder.Services.AddScoped<EProject.Application.Abstractions.Files.IFileUploadService, EProject.Infrastructure.Files.LocalFileUploadService>();

// Content Services
builder.Services.AddScoped<EProject.Application.Abstractions.Content.IAboutUsRepository, EProject.Infrastructure.Repositories.AboutUsRepository>();
builder.Services.AddScoped<EProject.Application.Content.AboutUsService>();
builder.Services.AddScoped<EProject.Application.Abstractions.Content.IContactUsRepository, EProject.Infrastructure.Repositories.ContactUsRepository>();
builder.Services.AddScoped<EProject.Application.Content.ContactUsService>();

// Member Services
builder.Services.AddScoped<EProject.Application.Members.IMemberRepository, EProject.Infrastructure.Repositories.MemberRepository>();
builder.Services.AddScoped<EProject.Application.Members.MemberService>();

// Other Locations
builder.Services.AddScoped<EProject.Application.Abstractions.OtherLocations.IOtherLocationRepository, EProject.Infrastructure.Repositories.OtherLocationRepository>();
builder.Services.AddScoped<EProject.Application.OtherLocations.OtherLocationService>();

// Programmes
builder.Services.AddScoped<EProject.Application.Abstractions.Programmes.IProgrammeRepository, EProject.Infrastructure.Repositories.ProgrammeRepository>();
builder.Services.AddScoped<EProject.Application.Programmes.ProgrammeService>();

// Gallery
builder.Services.AddScoped<EProject.Application.Abstractions.Gallery.IGalleryRepository, EProject.Infrastructure.Repositories.GalleryRepository>();
builder.Services.AddScoped<EProject.Application.Gallery.GalleryService>();

// Queries
builder.Services.AddScoped<EProject.Application.Abstractions.Queries.IQueryRepository, EProject.Infrastructure.Repositories.QueryRepository>();
builder.Services.AddScoped<EProject.Application.Queries.QueryService>();

// Notifications
builder.Services.AddScoped<EProject.Application.Abstractions.Notifications.IUserNotificationRepository, EProject.Infrastructure.Repositories.UserNotificationRepository>();
builder.Services.AddScoped<EProject.Application.Notifications.NotificationService>();

// Interactions
builder.Services.AddScoped<EProject.Application.Abstractions.Interactions.IProgrammeInterestRepository, EProject.Infrastructure.Repositories.ProgrammeInterestRepository>();
builder.Services.AddScoped<EProject.Application.Interactions.ProgrammeInterestService>();
builder.Services.AddScoped<EProject.Application.Abstractions.Interactions.IEmailInvitationRepository, EProject.Infrastructure.Repositories.EmailInvitationRepository>();
builder.Services.AddScoped<EProject.Application.Interactions.EmailInvitationService>();
builder.Services.AddScoped<DatabaseSeeder>();
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddScoped<IEmailService, MockEmailService>();
}
else
{
    builder.Services.AddScoped<IEmailService, SmtpEmailService>();
}

// JWT configuration

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT key is not configured.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("JWT issuer is not configured.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("JWT audience is not configured.");

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "JWT key must be at least 32 bytes long.");
}    

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.FromSeconds(30),

            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey))
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var authHeader = context.Request.Headers.Authorization.ToString();
                if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    if (context.Request.Cookies.TryGetValue(AuthController.AccessTokenCookieName, out var cookieToken)
                        && !string.IsNullOrWhiteSpace(cookieToken))
                    {
                        context.Token = cookieToken;
                    }
                }
                return Task.CompletedTask;
            },
            OnTokenValidated = async context =>
            {
                var userIdStr = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var tvStr = context.Principal?.FindFirstValue("tv");
                if (!int.TryParse(userIdStr, out var userId))
                {
                    context.Fail("Invalid token subject.");
                    return;
                }

                var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var userState = await db.Users
                    .AsNoTracking()
                    .Where(u => u.Id == userId)
                    .Select(u => new { u.IsActive, u.TokenVersion })
                    .FirstOrDefaultAsync();

                if (userState is null || !userState.IsActive)
                {
                    context.Fail("Account is no longer active.");
                    return;
                }

                if (int.TryParse(tvStr, out var tokenVersion) && tokenVersion != userState.TokenVersion)
                {
                    context.Fail("Token has been revoked.");
                }
            }
        };
    });

builder.Services.AddAuthorization();

// Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            message = "Too many requests. Please try again later."
        }, token);
    };

    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));

    options.AddPolicy("strict", httpContext =>
    {
        var userId = httpContext.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        var partitionKey = !string.IsNullOrEmpty(userId)
            ? $"user:{userId}"
            : $"ip:{httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"}";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: partitionKey,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });
    });
});

// Forwarded Headers (for reverse proxy / Azure App Service IP resolution)
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// Controllers / OpenAPI
builder.Services.AddControllers(options =>
{
    options.Filters.AddService<AdminAuditLogFilter>();
});
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseForwardedHeaders();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            message = "An unexpected error occurred."
        });
    });
});

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
        var seeder = scope.ServiceProvider
            .GetRequiredService<DatabaseSeeder>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        var adminUsername = configuration["SeedAdmin:Username"]
            ?? throw new InvalidOperationException(
                "SeedAdmin:Username is not configured.");

        var adminEmail = configuration["SeedAdmin:Email"]
            ?? throw new InvalidOperationException(
                "SeedAdmin:Email is not configured.");

        var adminPassword = configuration["SeedAdmin:Password"]
            ?? throw new InvalidOperationException(
                "SeedAdmin:Password is not configured.");

        await seeder.SeedAsync(
            adminUsername,
            adminEmail,
            adminPassword);
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    if (!context.Request.Path.StartsWithSegments("/openapi"))
    {
        context.Response.Headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";
    }
    await next();
});

app.UseStaticFiles();

app.UseCors("ClientWeb");

// CSRF check for cookie-authenticated state-changing requests (Bearer API clients are exempt)
app.Use(async (context, next) =>
{
    var method = context.Request.Method;
    var isMutating = HttpMethods.IsPost(method) ||
                     HttpMethods.IsPut(method) ||
                     HttpMethods.IsPatch(method) ||
                     HttpMethods.IsDelete(method);

    if (isMutating)
    {
        var hasAuthCookie = context.Request.Cookies.ContainsKey(AuthController.AccessTokenCookieName) ||
                            context.Request.Cookies.ContainsKey(AuthController.RefreshTokenCookieName);
        var hasBearer = context.Request.Headers.Authorization.ToString()
            .StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase);

        if (hasAuthCookie && !hasBearer)
        {
            var csrfHeader = context.Request.Headers["X-Requested-With"].ToString();
            if (!string.Equals(csrfHeader, "HeritageTrail", StringComparison.Ordinal))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { message = "CSRF validation failed." });
                return;
            }
        }
    }

    await next();
});

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }