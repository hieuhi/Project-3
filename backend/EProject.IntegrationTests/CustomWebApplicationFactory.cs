using EProject.Application.Abstractions.Email;
using EProject.Application.Abstractions.Security;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using EProject.Infrastructure.Email;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EProject.IntegrationTests;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = "IntegrationDb_" + Guid.NewGuid().ToString("N");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseSetting("Jwt:Key", "integration-test-super-secret-jwt-key-32-bytes!");
        builder.UseSetting("Jwt:Issuer", "EProject.API");
        builder.UseSetting("Jwt:Audience", "EProject.Client");
        builder.UseSetting("Jwt:ExpiresMinutes", "30");
        builder.UseSetting("Cors:AllowedOrigins:0", "http://localhost:5173");
        builder.UseSetting("Cors:AllowedOrigins:1", "http://localhost:5174");
        builder.UseSetting("Email:Provider", "Mock");
        builder.UseSetting("Email:From", "no-reply@eproject.local");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));

            services.RemoveAll<IEmailService>();
            services.AddScoped<IEmailService, MockEmailService>();

            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            db.Database.EnsureCreated();
            SeedTestData(db, hasher);
        });
    }

    private static void SeedTestData(AppDbContext db, IPasswordHasher hasher)
    {
        if (db.Roles.Any()) return;

        var adminRole = new Role { Name = "Admin" };
        var userRole = new Role { Name = "User" };
        db.Roles.AddRange(adminRole, userRole);
        db.SaveChanges();

        var admin = new User
        {
            Username = "admin",
            Email = "admin@test.local",
            PasswordHash = hasher.Hash("Admin@123456"),
            IsActive = true,
            EmailVerified = true,
            UserRoles = [new UserRole { RoleId = adminRole.Id }]
        };

        var alice = new User
        {
            Username = "alice",
            Email = "alice@test.local",
            PasswordHash = hasher.Hash("Alice@12345"),
            IsActive = true,
            EmailVerified = true,
            Profile = new UserProfile { FullName = "Alice Tester", DateOfBirth = new DateTime(1995, 5, 1) },
            UserRoles = [new UserRole { RoleId = userRole.Id }]
        };

        var bob = new User
        {
            Username = "bob",
            Email = "bob@test.local",
            PasswordHash = hasher.Hash("Bob@12345"),
            IsActive = true,
            EmailVerified = false,
            Profile = new UserProfile { FullName = "Bob Unverified", DateOfBirth = new DateTime(1998, 8, 8) },
            UserRoles = [new UserRole { RoleId = userRole.Id }]
        };

        var charlie = new User
        {
            Username = "charlie",
            Email = "charlie@test.local",
            PasswordHash = hasher.Hash("Charlie@123"),
            IsActive = true,
            EmailVerified = true,
            Profile = new UserProfile { FullName = "Charlie LockTest", DateOfBirth = new DateTime(1997, 7, 7) },
            UserRoles = [new UserRole { RoleId = userRole.Id }]
        };

        db.Users.AddRange(admin, alice, bob, charlie);
        db.SaveChanges();

        var category = new HeritageCategory { Name = "Temples", Slug = "temples", IsActive = true };
        db.HeritageCategories.Add(category);
        db.SaveChanges();

        db.HeritageSites.Add(new HeritageSite
        {
            CategoryId = category.Id,
            Name = "Temple of Literature",
            Slug = "temple-of-literature",
            Location = "Hanoi",
            HistoricalBackground = "<p>Historic university.</p>",
            ArchitectureAndSignificance = "<p>Classic courtyard.</p>",
            IsActive = true,
            IsFeatured = true,
            CreatedByUserId = admin.Id
        });

        db.Programmes.Add(new Programme
        {
            Title = "Calligraphy Night",
            Slug = "calligraphy-night",
            FullDescription = "<p>Evening workshop.</p>",
            Location = "Hanoi",
            StartDate = DateTime.UtcNow.AddDays(10),
            MaxParticipants = 20,
            MinAge = 12,
            IsFree = true,
            IsActive = true,
            CreatedByUserId = admin.Id
        });

        db.SaveChanges();
    }
}
