using EProject.Domain.Entities;
namespace EProject.Application.Abstractions.Content;
public interface IAboutUsRepository
{
    Task<IReadOnlyList<AboutUsSection>> GetAllAsync(CancellationToken ct = default);
    Task<AboutUsSection?> GetByIdAsync(int id, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}