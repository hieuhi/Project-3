using EProject.Application.Abstractions.Content;
using EProject.Application.Abstractions.Security;

namespace EProject.Application.Content;

public sealed class ContactUsService
{
    private readonly IContactUsRepository _repo;
    private readonly IHtmlSanitizer _sanitizer;

    public ContactUsService(IContactUsRepository repo, IHtmlSanitizer sanitizer)
    {
        _repo = repo;
        _sanitizer = sanitizer;
    }

    public async Task<ContactUsDto?> GetAsync(CancellationToken ct = default)
    {
        var item = await _repo.GetAsync(ct);
        if (item is null) return null;

        return new ContactUsDto
        {
            Id = item.Id, Address = item.Address, Phone = item.Phone,
            Email = item.Email, MapEmbedUrl = item.MapEmbedUrl, Description = item.Description
        };
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(UpdateContactUsRequest? req, CancellationToken ct = default)
    {
        if (req is null) return (false, "Request is required.");
        
        var item = await _repo.GetAsync(ct);
        if (item is null) return (false, "Contact info not found.");

        var address = (req.Address ?? "").Trim();
        var email = (req.Email ?? "").Trim();
        
        if (string.IsNullOrWhiteSpace(address)) return (false, "Address is required.");
        if (string.IsNullOrWhiteSpace(email)) return (false, "Email is required.");

        item.Address = address;
        item.Phone = req.Phone?.Trim();
        item.Email = email;
        item.MapEmbedUrl = req.MapEmbedUrl?.Trim();
        item.Description = _sanitizer.Sanitize(req.Description);
        item.UpdatedAt = DateTime.UtcNow;

        await _repo.SaveChangesAsync(ct);
        return (true, null);
    }
}