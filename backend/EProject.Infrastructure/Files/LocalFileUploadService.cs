using EProject.Application.Abstractions.Files;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace EProject.Infrastructure.Files;

public sealed class LocalFileUploadService : IFileUploadService
{
    private const long HardLimitBytes = 5L * 1024 * 1024;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;

    public LocalFileUploadService(IWebHostEnvironment env, IConfiguration config)
    {
        _env = env;
        _config = config;
    }

    public async Task<(bool Success, string? Error, string? Url)> SaveAsync(Stream stream, string fileName, long length, CancellationToken cancellationToken = default)
    {
        if (length <= 0) return (false, "File is empty.", null);

        var maxMb = _config.GetValue<int?>("FileUpload:MaxSizeMb") ?? 5;
        var maxBytes = Math.Min((long)maxMb * 1024 * 1024, HardLimitBytes);
        if (length > maxBytes) return (false, $"File exceeds {maxMb} MB limit.", null);

        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext)) return (false, "Only .jpg, .jpeg, .png, .webp, .gif files are allowed.", null);

        var uploadsDir = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads");
        Directory.CreateDirectory(uploadsDir);

        var uniqueName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(uploadsDir, uniqueName);

        using (var output = new FileStream(fullPath, FileMode.CreateNew))
        {
            await stream.CopyToAsync(output, cancellationToken);
        }

        return (true, null, $"/uploads/{uniqueName}");
    }
}