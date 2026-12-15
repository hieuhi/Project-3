using EProject.Application.Abstractions.Security;
using EProject.Domain.Entities;
using EProject.Domain.Enums;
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
        await SeedHeritageSitesAsync(cancellationToken);
        await SeedProgrammesAsync(cancellationToken);
        await SeedGalleryImagesAsync(cancellationToken);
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

    private async Task SeedHeritageSitesAsync(CancellationToken ct)
    {
        var categories = await _dbContext.HeritageCategories
            .ToDictionaryAsync(c => c.Slug, c => c.Id, ct);

        var defaultSites = new[]
        {
            (
                CategorySlug: "forts",
                Name: "Ho Dynasty Citadel",
                Slug: "ho-dynasty-citadel",
                Location: "Thanh Hoa, Vietnam",
                ShortDescription: "14th-century stone citadel built with massive interlocking limestone blocks.",
                HistoricalBackground: "<p>Constructed in 1397 under the Ho Dynasty, the citadel served as the political and military capital of Dai Ngu and stands as a remarkable feat of medieval Vietnamese engineering.</p>",
                ArchitectureAndSignificance: "<p>Built according to feng shui principles using monumental dry-stone masonry without mortar, earning UNESCO World Heritage status in 2011.</p>",
                IsFeatured: true,
                ImageUrl: "https://images.unsplash.com/photo-1583417319070-4a69db38a482?auto=format&fit=crop&w=1200&q=80"
            ),
            (
                CategorySlug: "palaces",
                Name: "Imperial City of Hue",
                Slug: "imperial-city-of-hue",
                Location: "Hue, Thua Thien Hue",
                ShortDescription: "Walled palace complex and former imperial capital of the Nguyen Dynasty.",
                HistoricalBackground: "<p>Established in 1804 by Emperor Gia Long along the Perfume River, the Imperial City functioned as the administrative heart of Vietnam for over 140 years.</p>",
                ArchitectureAndSignificance: "<p>Encompasses ornate Meridian Gate, Thai Hoa Palace, royal temples, and defensive moats arranged along a sacred axial layout.</p>",
                IsFeatured: true,
                ImageUrl: "https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?auto=format&fit=crop&w=1200&q=80"
            ),
            (
                CategorySlug: "museums",
                Name: "Vietnam National Museum of History",
                Slug: "vietnam-national-museum-of-history",
                Location: "Hoan Kiem, Hanoi",
                ShortDescription: "Indochinese architectural landmark housing artifacts spanning prehistoric to modern Vietnam.",
                HistoricalBackground: "<p>Designed by French architect Ernest Hebrard and completed in 1932, the museum preserves Dong Son bronze drums, Cham sculptures, and imperial treasures.</p>",
                ArchitectureAndSignificance: "<p>A celebrated blend of French Beaux-Arts structure and traditional East Asian tiered roofs and octagonal pavilions.</p>",
                IsFeatured: false,
                ImageUrl: "https://images.unsplash.com/photo-1528127269322-539801943592?auto=format&fit=crop&w=1200&q=80"
            ),
            (
                CategorySlug: "temples",
                Name: "Temple of Literature",
                Slug: "temple-of-literature",
                Location: "Dong Da, Hanoi",
                ShortDescription: "11th-century Confucian temple and Vietnam's first national university.",
                HistoricalBackground: "<p>Founded in 1070 under Emperor Ly Thanh Tong, Van Mieu - Quoc Tu Giam educated generations of scholars and mandarins for more than seven centuries.</p>",
                ArchitectureAndSignificance: "<p>Features five tranquil courtyards, Khue Van Pavilion, and 82 stone doctoral stelae resting on carved stone tortoises.</p>",
                IsFeatured: true,
                ImageUrl: "https://images.unsplash.com/photo-1509030450996-dd1a26dda07a?auto=format&fit=crop&w=1200&q=80"
            ),
            (
                CategorySlug: "monuments",
                Name: "My Son Sanctuary",
                Slug: "my-son-sanctuary",
                Location: "Duy Xuyen, Quang Nam",
                ShortDescription: "Cluster of ancient Hindu temple-towers built by the Champa Kingdom.",
                HistoricalBackground: "<p>Spanning from the 4th to the 13th centuries, My Son served as the religious and royal burial center of the Champa civilization in central Vietnam.</p>",
                ArchitectureAndSignificance: "<p>Renowned for intricate baked-brick towers erected without visible mortar and expressive sandstone reliefs dedicated to Shiva.</p>",
                IsFeatured: false,
                ImageUrl: "https://images.unsplash.com/photo-1570366583862-f91883984fde?auto=format&fit=crop&w=1200&q=80"
            )
        };

        foreach (var item in defaultSites)
        {
            if (!categories.TryGetValue(item.CategorySlug, out var categoryId)) continue;

            var exists = await _dbContext.HeritageSites
                .AnyAsync(s => s.Slug == item.Slug, ct);

            if (exists) continue;

            var site = new HeritageSite
            {
                CategoryId = categoryId,
                Name = item.Name,
                Slug = item.Slug,
                Location = item.Location,
                ShortDescription = item.ShortDescription,
                HistoricalBackground = item.HistoricalBackground,
                ArchitectureAndSignificance = item.ArchitectureAndSignificance,
                IsFeatured = item.IsFeatured,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            site.Images.Add(new HeritageSiteImage
            {
                HeritageSite = site,
                ImageUrl = item.ImageUrl,
                Caption = item.Name,
                IsPrimary = true,
                DisplayOrder = 1
            });

            await _dbContext.HeritageSites.AddAsync(site, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
    }

    private async Task SeedProgrammesAsync(CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var defaultProgrammes = new[]
        {
            (
                Title: "Old Quarter Heritage Walk",
                Slug: "old-quarter-heritage-walk",
                ShortDescription: "Guided architectural walk through Hanoi's historic guild streets and tube houses.",
                FullDescription: "<p>Join conservation architects and local historians for a 3-hour morning walk exploring communal houses, ancient shophouses, and hidden courtyards in Hanoi's Old Quarter.</p>",
                Type: ProgrammeType.HeritageWalk,
                Location: "Hoan Kiem District, Hanoi",
                StartDate: now.AddDays(14),
                EndDate: (DateTime?)now.AddDays(14).AddHours(3),
                CoverImageUrl: "https://images.unsplash.com/photo-1555921015-5532091f6026?auto=format&fit=crop&w=1200&q=80",
                MinAge: (int?)null,
                IsFree: true,
                MaxParticipants: (int?)30
            ),
            (
                Title: "Hue Royal Architecture Exhibition",
                Slug: "hue-royal-architecture-exhibition",
                ShortDescription: "Curated exhibition of archival blueprints, wooden joinery, and royal court heritage.",
                FullDescription: "<p>Explore rare restoration drawings, traditional lacquerware techniques, and wooden structural models from the Nguyen Dynasty palaces in Hue.</p>",
                Type: ProgrammeType.Exhibition,
                Location: "Imperial Citadel, Hue",
                StartDate: now.AddDays(28),
                EndDate: (DateTime?)now.AddDays(35),
                CoverImageUrl: "https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?auto=format&fit=crop&w=1200&q=80",
                MinAge: (int?)12,
                IsFree: true,
                MaxParticipants: (int?)50
            ),
            (
                Title: "Hoi An Lantern & Craft Workshop",
                Slug: "hoi-an-lantern-craft-workshop",
                ShortDescription: "Hands-on heritage craft evening learning silk lantern framing with local artisans.",
                FullDescription: "<p>Experience centuries-old Hoi An craftsmanship by assembling a bamboo-and-silk lantern while learning about the ancient trading port's multicultural heritage.</p>",
                Type: ProgrammeType.Cultural,
                Location: "Ancient Town, Hoi An",
                StartDate: now.AddDays(45),
                EndDate: (DateTime?)now.AddDays(45).AddHours(4),
                CoverImageUrl: "https://images.unsplash.com/photo-1540611025311-01df3cef54b5?auto=format&fit=crop&w=1200&q=80",
                MinAge: (int?)null,
                IsFree: true,
                MaxParticipants: (int?)25
            ),
            (
                Title: "Temple of Literature Calligraphy Night",
                Slug: "temple-of-literature-calligraphy-night",
                ShortDescription: "Evening cultural programme celebrating classical scholarship and traditional ink art.",
                FullDescription: "<p>An illuminating evening inside Van Mieu featuring live calligraphy demonstrations, scholarly talks on doctoral stelae, and traditional acoustic music.</p>",
                Type: ProgrammeType.Awareness,
                Location: "Temple of Literature, Hanoi",
                StartDate: now.AddDays(60),
                EndDate: (DateTime?)now.AddDays(60).AddHours(3),
                CoverImageUrl: "https://images.unsplash.com/photo-1509030450996-dd1a26dda07a?auto=format&fit=crop&w=1200&q=80",
                MinAge: (int?)10,
                IsFree: true,
                MaxParticipants: (int?)40
            )
        };

        foreach (var item in defaultProgrammes)
        {
            var exists = await _dbContext.Programmes
                .AnyAsync(p => p.Slug == item.Slug, ct);

            if (exists) continue;

            await _dbContext.Programmes.AddAsync(new Programme
            {
                Title = item.Title,
                Slug = item.Slug,
                ShortDescription = item.ShortDescription,
                FullDescription = item.FullDescription,
                ProgrammeType = item.Type,
                Location = item.Location,
                StartDate = item.StartDate,
                EndDate = item.EndDate,
                CoverImageUrl = item.CoverImageUrl,
                MinAge = item.MinAge,
                IsFree = item.IsFree,
                MaxParticipants = item.MaxParticipants,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
    }

    private async Task SeedGalleryImagesAsync(CancellationToken ct)
    {
        var defaultGallery = new (string ImageUrl, string Caption, int Order)[]
        {
            ("https://images.unsplash.com/photo-1540611025311-01df3cef54b5?auto=format&fit=crop&w=1200&q=80", "Lantern-lit riverside facades in Hoi An Ancient Town", 1),
            ("https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?auto=format&fit=crop&w=1200&q=80", "Meridian Gate and reflection moat at the Imperial City of Hue", 2),
            ("https://images.unsplash.com/photo-1509030450996-dd1a26dda07a?auto=format&fit=crop&w=1200&q=80", "Courtyard pavilion at the Temple of Literature in Hanoi", 3),
            ("https://images.unsplash.com/photo-1555921015-5532091f6026?auto=format&fit=crop&w=1200&q=80", "Morning light across Hanoi's historic Old Quarter rooftops", 4),
            ("https://images.unsplash.com/photo-1583417319070-4a69db38a482?auto=format&fit=crop&w=1200&q=80", "Limestone ramparts and archways of ancient Vietnamese citadels", 5),
            ("https://images.unsplash.com/photo-1528127269322-539801943592?auto=format&fit=crop&w=1200&q=80", "Cultural landscape and heritage trails of northern Vietnam", 6)
        };

        foreach (var (imageUrl, caption, order) in defaultGallery)
        {
            var exists = await _dbContext.GalleryImages
                .AnyAsync(g => g.Caption == caption, ct);

            if (exists) continue;

            await _dbContext.GalleryImages.AddAsync(new GalleryImage
            {
                ImageUrl = imageUrl,
                Caption = caption,
                DisplayOrder = order,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
    }
}