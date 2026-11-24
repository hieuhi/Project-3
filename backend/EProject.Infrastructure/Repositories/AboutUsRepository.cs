using EProject.Application.Abstractions.Content;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace EProject.Infrastructure.Repositories;
public sealed class AboutUsRepository : IAboutUsRepository
{
    private readonly AppDbContext _db;
    public AboutUsRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<AboutUsSection>> GetAllAsync(CancellationToken ct = default)
        => await _db.AboutUsSections.OrderBy(x => x.DisplayOrder).ToListAsync(ct);

    public Task<AboutUsSection?> GetByIdAsync(int id, CancellationToken ct = default)
        => _db.AboutUsSections.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}