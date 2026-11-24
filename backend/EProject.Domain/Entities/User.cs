namespace EProject.Domain.Entities;

public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    // HeritageTrail navigations (no new columns on Users table)

    public UserProfile? Profile { get; set; }

    public ICollection<HeritageSite> CreatedHeritageSites { get; set; } = new List<HeritageSite>();

    public ICollection<HeritageSite> UpdatedHeritageSites { get; set; } = new List<HeritageSite>();

    public ICollection<OtherHeritageLocation> CreatedOtherLocations { get; set; } = new List<OtherHeritageLocation>();

    public ICollection<Programme> CreatedProgrammes { get; set; } = new List<Programme>();

    public ICollection<ProgrammeInterest> ProgrammeInterests { get; set; } = new List<ProgrammeInterest>();

    public ICollection<ProgrammeInterest> ProcessedProgrammeInterests { get; set; } = new List<ProgrammeInterest>();

    public ICollection<Query> Queries { get; set; } = new List<Query>();

    public ICollection<QueryResponse> QueryResponses { get; set; } = new List<QueryResponse>();

    public ICollection<EmailInvitation> SentInvitations { get; set; } = new List<EmailInvitation>();

    public ICollection<GalleryImage> UploadedGalleryImages { get; set; } = new List<GalleryImage>();

    public ICollection<AboutUsSection> UpdatedAboutUsSections { get; set; } = new List<AboutUsSection>();

    public ICollection<ContactUs> UpdatedContactUs { get; set; } = new List<ContactUs>();
}