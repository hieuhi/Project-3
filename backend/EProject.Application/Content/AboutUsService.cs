using EProject.Application.Abstractions.Content;
using EProject.Application.Abstractions.Security;

namespace EProject.Application.Content;

public sealed class AboutUsService
{
    private readonly IAboutUsRepository _repo;
    private readonly IHtmlSanitizer _sanitizer;

    public AboutUsService(IAboutUsRepository repo, IHtmlSanitizer sanitizer)
    {
        _repo = repo;
        _sanitizer = sanitizer;
    }

    public async Task<IReadOnlyList<AboutUsDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _repo.GetAllAsync(ct);
        return items.Select(x => new AboutUsDto
        {
            Id = x.Id, Key = x.Key, Title = x.Title,
            BodyHtml = x.BodyHtml, DisplayOrder = x.DisplayOrder
        }).ToList();
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(int id, UpdateAboutUsRequest? req, CancellationToken ct = default)
    {
        if (req is null) return (false, "Request is required.");
        
        var item = await _repo.GetByIdAsync(id, ct);
        if (item is null) return (false, "Section not found.");

        var title = (req.Title ?? "").Trim();
        if (string.IsNullOrWhiteSpace(title)) return (false, "Title is required.");

        item.Title = title;
        item.BodyHtml = _sanitizer.Sanitize(req.BodyHtml);
        item.UpdatedAt = DateTime.UtcNow;

        await _repo.SaveChangesAsync(ct);
        return (true, null);
    }
}