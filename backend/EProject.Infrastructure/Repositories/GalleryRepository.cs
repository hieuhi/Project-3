using EProject.Application.Abstractions.Gallery;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EProject.Infrastructure.Repositories;

public sealed class GalleryRepository : IGalleryRepository
{
    private readonly AppDbContext _db;
    public GalleryRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<GalleryImage>> GetAllAsync(CancellationToken ct = default)
        => await _db.GalleryImages.OrderBy(x => x.DisplayOrder).ThenByDescending(x => x.CreatedAt).Take(500).ToListAsync(ct);

    public Task<GalleryImage?> GetByIdAsync(int id, CancellationToken ct = default)
        => _db.GalleryImages.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(GalleryImage img, CancellationToken ct = default) 
        => await _db.GalleryImages.AddAsync(img, ct);

    public void Remove(GalleryImage img) 
        => _db.GalleryImages.Remove(img);

    public Task SaveChangesAsync(CancellationToken ct = default) 
        => _db.SaveChangesAsync(ct);
}