using EProject.Domain.Entities;
namespace EProject.Application.Abstractions.Interactions;

public interface IProgrammeInterestRepository
{
    Task AddAsync(ProgrammeInterest interest, CancellationToken ct = default);
    Task<IReadOnlyList<ProgrammeInterest>> GetAllWithDetailsAsync(CancellationToken ct = default);
    Task<ProgrammeInterest?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<ProgrammeInterest>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<bool> ExistsAsync(int programmeId, int userId, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task<int> CountApprovedByProgrammeIdAsync(int programmeId, CancellationToken ct = default);
}
