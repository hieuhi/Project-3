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
            .AllowAnyHeader()
            .AllowAnyMethod()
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

            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// Controllers / OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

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
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseCors("ClientWeb");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();