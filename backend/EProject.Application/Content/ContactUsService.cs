using System.Text.RegularExpressions;
using EProject.Application.Abstractions.Content;
using EProject.Application.Abstractions.Security;

namespace EProject.Application.Content;

public sealed class ContactUsService
{
    private static readonly Regex IframeSrcRegex = new("src=[\"']([^\"']+)[\"']", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly HashSet<string> AllowedMapHosts = new(StringComparer.OrdinalIgnoreCase)
    {
        "www.google.com",
        "maps.google.com"
    };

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

        var rawMap = req.MapEmbedUrl?.Trim();
        if (!string.IsNullOrWhiteSpace(rawMap))
        {
            var match = IframeSrcRegex.Match(rawMap);
            var candidate = match.Success ? match.Groups[1].Value.Trim() : rawMap;

            if (!IsAllowedGoogleMapsUrl(candidate))
            {
                return (false, "Map embed URL must be a valid HTTPS Google Maps URL (www.google.com/maps or maps.google.com/maps).");
            }

            rawMap = candidate;
        }

        item.Address = address;
        item.Phone = req.Phone?.Trim();
        item.Email = email;
        item.MapEmbedUrl = rawMap;
        item.Description = _sanitizer.Sanitize(req.Description);
        item.UpdatedAt = DateTime.UtcNow;

        await _repo.SaveChangesAsync(ct);
        return (true, null);
    }

    public static bool IsAllowedGoogleMapsUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return false;
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) return false;
        if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)) return false;
        if (!AllowedMapHosts.Contains(uri.Host)) return false;
        return uri.AbsolutePath.StartsWith("/maps", StringComparison.OrdinalIgnoreCase);
    }
}