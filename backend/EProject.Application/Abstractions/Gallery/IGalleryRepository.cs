using EProject.Domain.Entities;
namespace EProject.Application.Abstractions.Gallery;
public interface IGalleryRepository
{
    Task<IReadOnlyList<GalleryImage>> GetAllAsync(CancellationToken ct = default);
    Task<GalleryImage?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(GalleryImage img, CancellationToken ct = default);
    void Remove(GalleryImage img);
    Task SaveChangesAsync(CancellationToken ct = default);
}