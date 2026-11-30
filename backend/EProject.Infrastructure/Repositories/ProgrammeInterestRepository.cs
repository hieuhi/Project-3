using EProject.Application.Abstractions.Interactions;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EProject.Infrastructure.Repositories;

public sealed class ProgrammeInterestRepository : IProgrammeInterestRepository
{
    private readonly AppDbContext _db;
    public ProgrammeInterestRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(ProgrammeInterest interest, CancellationToken ct = default) 
        => await _db.ProgrammeInterests.AddAsync(interest, ct);

    public async Task<IReadOnlyList<ProgrammeInterest>> GetAllWithDetailsAsync(CancellationToken ct = default)
        => await _db.ProgrammeInterests
            .Include(x => x.Programme)
            .Include(x => x.User)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

    public Task<ProgrammeInterest?> GetByIdAsync(int id, CancellationToken ct = default)
        => _db.ProgrammeInterests.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<ProgrammeInterest>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        => await _db.ProgrammeInterests
            .Include(x => x.Programme)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

        public Task<int> CountApprovedByProgrammeIdAsync(int programmeId, CancellationToken ct = default)
        => _db.ProgrammeInterests.CountAsync(x => x.ProgrammeId == programmeId && x.Status == EProject.Domain.Enums.ProgrammeInterestStatus.Approved, ct);
    public Task SaveChangesAsync(CancellationToken ct = default) 
        => _db.SaveChangesAsync(ct);
}
