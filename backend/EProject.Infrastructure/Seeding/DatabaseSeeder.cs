using EProject.Application.Abstractions.Security;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EProject.Infrastructure.Seeding;

public sealed class DatabaseSeeder
{
    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public DatabaseSeeder(
        AppDbContext dbContext,
        IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task SeedAsync(
        string adminUsername,
        string adminEmail,
        string adminPassword,
        CancellationToken cancellationToken = default)
    {
        await SeedRolesAsync(cancellationToken);
        await SeedHeritageCategoriesAsync(cancellationToken);
        await SeedAboutUsSectionsAsync(cancellationToken);
        await SeedContactUsAsync(cancellationToken);
        await SeedAdminUserAsync(
            adminUsername, adminEmail, adminPassword, cancellationToken);
    }

    private async Task SeedRolesAsync(CancellationToken ct)
    {
        var defaultRoles = new[]
        {
            ("Admin", "System administrator"),
            ("User", "Registered member / customer"),
            ("Staff", "Programme / event staff")
        };

        foreach (var (name, description) in defaultRoles)
        {
            var exists = await _dbContext.Roles
                .AnyAsync(r => r.Name == name, ct);

            if (exists) continue;

            await _dbContext.Roles.AddAsync(new Role
            {
                Name = name,
                Description = description
            }, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
    }

    private async Task SeedHeritageCategoriesAsync(CancellationToken ct)
    {
        var defaultCategories = new (string Name, string Slug, int Order)[]
        {
            ("Forts", "forts", 1),
            ("Palaces", "palaces", 2),
            ("Museums", "museums", 3),
            ("Temples", "temples", 4),
            ("Monuments", "monuments", 5)
        };

        foreach (var (name, slug, order) in defaultCategories)
        {
            var exists = await _dbContext.HeritageCategories
                .AnyAsync(c => c.Slug == slug, ct);

            if (exists) continue;

            await _dbContext.HeritageCategories.AddAsync(new HeritageCategory
            {
                Name = name,
                Slug = slug,
                DisplayOrder = order
            }, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
    }

    private async Task SeedAboutUsSectionsAsync(CancellationToken ct)
    {
        var defaultSections = new (string Key, string Title, int Order)[]
        {
            ("what-we-do", "What We Do", 1),
            ("our-mission", "Our Mission", 2),
            ("our-team", "Our Team", 3),
            ("our-achievements", "Our Achievements", 4),
            ("our-supporters", "Our Supporters", 5),
            ("read-about-us", "Read About Us", 6)
        };

        foreach (var (key, title, order) in defaultSections)
        {
            var exists = await _dbContext.AboutUsSections
                .AnyAsync(s => s.Key == key, ct);

            if (exists) continue;

            await _dbContext.AboutUsSections.AddAsync(new AboutUsSection
            {
                Key = key,
                Title = title,
                BodyHtml = $"<p>{title} content to be filled by admin.</p>",
                DisplayOrder = order
            }, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
    }

    private async Task SeedContactUsAsync(CancellationToken ct)
    {
        var exists = await _dbContext.ContactUs.AnyAsync(ct);

        if (exists) return;

        await _dbContext.ContactUs.AddAsync(new ContactUs
        {
            Address = "To be updated by admin.",
            Email = "contact@heritagetrail.local"
        }, ct);

        await _dbContext.SaveChangesAsync(ct);
    }

    private async Task SeedAdminUserAsync(
        string adminUsername,
        string adminEmail,
        string adminPassword,
        CancellationToken ct)
    {
        var adminRole = await _dbContext.Roles
            .FirstOrDefaultAsync(r => r.Name == "Admin", ct);

        if (adminRole is null)
        {
            throw new InvalidOperationException(
                "Admin role was not seeded. Cannot seed admin user.");
        }

        var adminUser = await _dbContext.Users
            .Include(x => x.UserRoles)
            .FirstOrDefaultAsync(x => x.Username == adminUsername, ct);

        if (adminUser is null)
        {
            adminUser = new User
            {
                Username = adminUsername,
                Email = adminEmail,
                PasswordHash = _passwordHasher.Hash(adminPassword),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            adminUser.UserRoles.Add(new UserRole
            {
                User = adminUser,
                RoleId = adminRole.Id
            });

            await _dbContext.Users.AddAsync(adminUser, ct);
            await _dbContext.SaveChangesAsync(ct);

            return;
        }

        var hasAdminRole = adminUser.UserRoles
            .Any(x => x.RoleId == adminRole.Id);

        if (hasAdminRole) return;

        adminUser.UserRoles.Add(new UserRole
        {
            UserId = adminUser.Id,
            RoleId = adminRole.Id
        });

        await _dbContext.SaveChangesAsync(ct);
    }
}