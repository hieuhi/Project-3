using EProject.Application.Abstractions.Programmes;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EProject.Infrastructure.Repositories;

public sealed class ProgrammeRepository : IProgrammeRepository
{
    private readonly AppDbContext _db;
    public ProgrammeRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Programme>> GetAllAsync(CancellationToken ct = default)
        => await _db.Programmes.OrderByDescending(x => x.StartDate).Take(500).ToListAsync(ct);

    public Task<Programme?> GetByIdAsync(int id, CancellationToken ct = default)
        => _db.Programmes.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> ExistsBySlugAsync(string slug, int? excludeId, CancellationToken ct = default)
    {
        var query = _db.Programmes.Where(x => x.Slug == slug);
        if (excludeId.HasValue) query = query.Where(x => x.Id != excludeId.Value);
        return query.AnyAsync(ct);
    }

    public async Task AddAsync(Programme prog, CancellationToken ct = default) => await _db.Programmes.AddAsync(prog, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}