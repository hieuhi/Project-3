using EProject.Domain.Entities;
namespace EProject.Application.Abstractions.OtherLocations;
public interface IOtherLocationRepository
{
    Task<IReadOnlyList<OtherHeritageLocation>> GetActiveAsync(CancellationToken ct = default);
    Task<OtherHeritageLocation?> GetByIdAsync(int id, bool includeImages, CancellationToken ct = default);
    Task<bool> ExistsBySlugAsync(string slug, int? excludeId, CancellationToken ct = default);
    Task AddAsync(OtherHeritageLocation loc, CancellationToken ct = default);
    Task<OtherHeritageLocationImage?> GetImageByIdAsync(int imageId, CancellationToken ct = default);
    Task AddImageAsync(OtherHeritageLocationImage img, CancellationToken ct = default);
    void RemoveImage(OtherHeritageLocationImage img);
    Task SaveChangesAsync(CancellationToken ct = default);
}