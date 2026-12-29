using EProject.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EProject.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Auth
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // HeritageTrail
    public DbSet<HeritageCategory> HeritageCategories => Set<HeritageCategory>();
    public DbSet<HeritageSite> HeritageSites => Set<HeritageSite>();
    public DbSet<HeritageSiteImage> HeritageSiteImages => Set<HeritageSiteImage>();
    public DbSet<OtherHeritageLocation> OtherHeritageLocations => Set<OtherHeritageLocation>();
    public DbSet<OtherHeritageLocationImage> OtherHeritageLocationImages => Set<OtherHeritageLocationImage>();
    public DbSet<AboutUsSection> AboutUsSections => Set<AboutUsSection>();
    public DbSet<ContactUs> ContactUs => Set<ContactUs>();
    public DbSet<Programme> Programmes => Set<Programme>();
    public DbSet<ProgrammeInterest> ProgrammeInterests => Set<ProgrammeInterest>();
    public DbSet<Query> Queries => Set<Query>();
    public DbSet<QueryResponse> QueryResponses => Set<QueryResponse>();
    public DbSet<GalleryImage> GalleryImages => Set<GalleryImage>();
    public DbSet<EmailInvitation> EmailInvitations => Set<EmailInvitation>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<UserNotification> UserNotifications => Set<UserNotification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureAuth(modelBuilder);
        ConfigureHeritageCatalog(modelBuilder);
        ConfigureStaticContent(modelBuilder);
        ConfigureProgrammes(modelBuilder);
        ConfigureInteractions(modelBuilder);
        ConfigureProfileAndGallery(modelBuilder);
    }

    private static void ConfigureAuth(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Username).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Email).IsRequired().HasMaxLength(255);
            entity.Property(x => x.PasswordHash).IsRequired();
            entity.Property(x => x.EmailVerificationTokenHash).HasMaxLength(128);
            entity.Property(x => x.PasswordResetTokenHash).HasMaxLength(128);
            entity.HasIndex(x => x.Username).IsUnique();
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TokenHash).IsRequired().HasMaxLength(128);
            entity.Property(x => x.ReplacedByTokenHash).HasMaxLength(128);
            entity.Property(x => x.CreatedByIp).HasMaxLength(64);
            entity.HasIndex(x => x.TokenHash).IsUnique();
            entity.HasIndex(x => x.UserId);

            entity.HasOne(x => x.User)
                .WithMany(x => x.RefreshTokens)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AdminUsername).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Action).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Path).IsRequired().HasMaxLength(300);
            entity.Property(x => x.IpAddress).HasMaxLength(64);
            entity.Property(x => x.Details).HasMaxLength(1000);
            entity.HasIndex(x => x.CreatedAtUtc);
            entity.HasIndex(x => x.AdminUserId);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(50);
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(x => new { x.UserId, x.RoleId });

            entity.HasOne(x => x.User)
                .WithMany(x => x.UserRoles)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Role)
                .WithMany(x => x.UserRoles)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureHeritageCatalog(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HeritageCategory>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Slug).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.HasIndex(x => x.Name).IsUnique();
            entity.HasIndex(x => x.Slug).IsUnique();
        });

        modelBuilder.Entity<HeritageSite>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Slug).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Location).IsRequired().HasMaxLength(300);
            entity.Property(x => x.ShortDescription).HasMaxLength(500);
            entity.Property(x => x.HistoricalBackground).IsRequired();
            entity.Property(x => x.ArchitectureAndSignificance).IsRequired();
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.HasIndex(x => x.CategoryId);
            entity.HasIndex(x => x.IsFeatured);
            entity.HasIndex(x => x.IsActive);

            entity.HasOne(x => x.Category)
                .WithMany(x => x.HeritageSites)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedHeritageSites)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.UpdatedByUser)
                .WithMany(x => x.UpdatedHeritageSites)
                .HasForeignKey(x => x.UpdatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HeritageSiteImage>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ImageUrl).IsRequired().HasMaxLength(500);
            entity.Property(x => x.Caption).HasMaxLength(300);

            entity.HasOne(x => x.HeritageSite)
                .WithMany(x => x.Images)
                .HasForeignKey(x => x.HeritageSiteId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureStaticContent(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OtherHeritageLocation>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Slug).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Location).IsRequired().HasMaxLength(300);
            entity.Property(x => x.Description).IsRequired();
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.HasIndex(x => x.IsActive);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedOtherLocations)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OtherHeritageLocationImage>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ImageUrl).IsRequired().HasMaxLength(500);
            entity.Property(x => x.Caption).HasMaxLength(300);

            entity.HasOne(x => x.OtherHeritageLocation)
                .WithMany(x => x.Images)
                .HasForeignKey(x => x.OtherHeritageLocationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AboutUsSection>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Key).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
            entity.Property(x => x.BodyHtml).IsRequired();
            entity.HasIndex(x => x.Key).IsUnique();

            entity.HasOne(x => x.UpdatedByUser)
                .WithMany(x => x.UpdatedAboutUsSections)
                .HasForeignKey(x => x.UpdatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ContactUs>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Address).IsRequired().HasMaxLength(500);
            entity.Property(x => x.Phone).HasMaxLength(50);
            entity.Property(x => x.Email).IsRequired().HasMaxLength(255);
            entity.Property(x => x.MapEmbedUrl).HasMaxLength(1000);
            entity.Property(x => x.Description).HasMaxLength(2000);

            entity.HasOne(x => x.UpdatedByUser)
                .WithMany(x => x.UpdatedContactUs)
                .HasForeignKey(x => x.UpdatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureProgrammes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Programme>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Slug).IsRequired().HasMaxLength(200);
            entity.Property(x => x.ShortDescription).HasMaxLength(500);
            entity.Property(x => x.FullDescription).IsRequired();
            entity.Property(x => x.Location).HasMaxLength(300);
            entity.Property(x => x.CoverImageUrl).HasMaxLength(500);
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.HasIndex(x => x.ProgrammeType);
            entity.HasIndex(x => x.StartDate);
            entity.HasIndex(x => x.IsActive);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedProgrammes)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProgrammeInterest>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PhoneNumber).HasMaxLength(50);
            entity.Property(x => x.Message).HasMaxLength(1000);
            entity.HasIndex(x => new { x.ProgrammeId, x.UserId }).IsUnique();
            entity.HasIndex(x => x.Status);

            entity.HasOne(x => x.Programme)
                .WithMany(x => x.Interests)
                .HasForeignKey(x => x.ProgrammeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.User)
                .WithMany(x => x.ProgrammeInterests)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ProcessedByUser)
                .WithMany(x => x.ProcessedProgrammeInterests)
                .HasForeignKey(x => x.ProcessedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureInteractions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Query>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Subject).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Message).IsRequired().HasMaxLength(2000);
            entity.HasIndex(x => x.Status);
            entity.HasIndex(x => x.UserId);

            entity.HasOne(x => x.User)
                .WithMany(x => x.Queries)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<QueryResponse>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ResponseText).IsRequired().HasMaxLength(2000);

            entity.HasOne(x => x.Query)
                .WithMany(x => x.Responses)
                .HasForeignKey(x => x.QueryId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.AdminUser)
                .WithMany(x => x.QueryResponses)
                .HasForeignKey(x => x.AdminUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EmailInvitation>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RecipientEmail).IsRequired().HasMaxLength(255);
            entity.Property(x => x.RecipientName).HasMaxLength(150);
            entity.Property(x => x.PersonalMessage).HasMaxLength(1000);
            entity.Property(x => x.ErrorMessage).HasMaxLength(500);
            entity.HasIndex(x => new { x.SenderUserId, x.SentAt });

            entity.HasOne(x => x.HeritageSite)
                .WithMany(x => x.Invitations)
                .HasForeignKey(x => x.HeritageSiteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.SenderUser)
                .WithMany(x => x.SentInvitations)
                .HasForeignKey(x => x.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UserNotification>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Type).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Message).IsRequired().HasMaxLength(1000);
            entity.Property(x => x.LinkUrl).HasMaxLength(300);
            entity.HasIndex(x => new { x.UserId, x.IsRead, x.CreatedAtUtc });

            entity.HasOne(x => x.User)
                .WithMany(x => x.Notifications)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureProfileAndGallery(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).IsRequired().HasMaxLength(150);
            entity.Property(x => x.PhoneNumber).HasMaxLength(50);
            entity.Property(x => x.Gender).HasMaxLength(20);
            entity.Property(x => x.Address).HasMaxLength(500);
            entity.Property(x => x.Occupation).HasMaxLength(200);
            entity.Property(x => x.ProfessionalInfo).HasMaxLength(1000);
            entity.Property(x => x.ProfileImageUrl).HasMaxLength(500);
            entity.HasIndex(x => x.UserId).IsUnique();

            entity.HasOne(x => x.User)
                .WithOne(x => x.Profile)
                .HasForeignKey<UserProfile>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GalleryImage>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ImageUrl).IsRequired().HasMaxLength(500);
            entity.Property(x => x.Caption).HasMaxLength(300);
            entity.HasIndex(x => x.DisplayOrder);
            entity.HasIndex(x => x.IsActive);

            entity.HasOne(x => x.UploadedByUser)
                .WithMany(x => x.UploadedGalleryImages)
                .HasForeignKey(x => x.UploadedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}