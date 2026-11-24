using EProject.Domain.Entities;
namespace EProject.Application.Abstractions.Programmes;
public interface IProgrammeRepository
{
    Task<IReadOnlyList<Programme>> GetAllAsync(CancellationToken ct = default);
    Task<Programme?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsBySlugAsync(string slug, int? excludeId, CancellationToken ct = default);
    Task AddAsync(Programme prog, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}