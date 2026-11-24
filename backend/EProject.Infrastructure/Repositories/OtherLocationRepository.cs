using EProject.Application.Abstractions.OtherLocations;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EProject.Infrastructure.Repositories;

public sealed class OtherLocationRepository : IOtherLocationRepository
{
    private readonly AppDbContext _db;
    public OtherLocationRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<OtherHeritageLocation>> GetActiveAsync(CancellationToken ct = default)
        => await _db.OtherHeritageLocations.Include(x => x.Images).Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(ct);

    public Task<OtherHeritageLocation?> GetByIdAsync(int id, bool includeImages, CancellationToken ct = default)
    {
        var query = _db.OtherHeritageLocations.AsQueryable();
        if (includeImages) query = query.Include(x => x.Images);
        return query.FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public Task<bool> ExistsBySlugAsync(string slug, int? excludeId, CancellationToken ct = default)
    {
        var query = _db.OtherHeritageLocations.Where(x => x.Slug == slug);
        if (excludeId.HasValue) query = query.Where(x => x.Id != excludeId.Value);
        return query.AnyAsync(ct);
    }

    public async Task AddAsync(OtherHeritageLocation loc, CancellationToken ct = default) => await _db.OtherHeritageLocations.AddAsync(loc, ct);

    public Task<OtherHeritageLocationImage?> GetImageByIdAsync(int imageId, CancellationToken ct = default)
        => _db.OtherHeritageLocationImages.FirstOrDefaultAsync(x => x.Id == imageId, ct);

    public async Task AddImageAsync(OtherHeritageLocationImage img, CancellationToken ct = default) => await _db.OtherHeritageLocationImages.AddAsync(img, ct);

    public void RemoveImage(OtherHeritageLocationImage img) => _db.OtherHeritageLocationImages.Remove(img);

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}