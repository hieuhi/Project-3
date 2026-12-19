using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using EProject.Application.Abstractions.Files;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using SkiaSharp;

namespace EProject.Infrastructure.Files;

public sealed class LocalFileUploadService : IFileUploadService
{
    private const long HardLimitBytes = 5L * 1024 * 1024;
    private const int MaxDimension = 6000;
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

        await using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer, cancellationToken);
        if (buffer.Length == 0 || buffer.Length > maxBytes)
            return (false, $"File exceeds {maxMb} MB limit.", null);

        var rawBytes = buffer.ToArray();
        if (!HasValidImageSignature(ext, rawBytes, rawBytes.Length))
            return (false, "Invalid image file content.", null);

        // Decode and re-encode via SkiaSharp to validate image integrity and strip EXIF/IPTC/XMP metadata
        using var bitmap = SKBitmap.Decode(rawBytes);
        if (bitmap is null)
            return (false, "Invalid or corrupted image file.", null);

        if (bitmap.Width <= 0 || bitmap.Height <= 0 || bitmap.Width > MaxDimension || bitmap.Height > MaxDimension)
            return (false, $"Image dimensions must not exceed {MaxDimension}x{MaxDimension}px.", null);

        var (format, quality, outputExt) = ext switch
        {
            ".jpg" or ".jpeg" => (SKEncodedImageFormat.Jpeg, 88, ext),
            ".png" => (SKEncodedImageFormat.Png, 100, ".png"),
            ".webp" => (SKEncodedImageFormat.Webp, 88, ".webp"),
            ".gif" => (SKEncodedImageFormat.Png, 100, ".png"),
            _ => (SKEncodedImageFormat.Png, 100, ".png")
        };

        using var image = SKImage.FromBitmap(bitmap);
        using var encodedData = image.Encode(format, quality);
        if (encodedData is null)
            return (false, "Failed to process image file.", null);

        var uniqueName = $"{Guid.NewGuid():N}{outputExt}";

        var blobConnectionString = _config["FileUpload:AzureBlobConnectionString"];
        if (!string.IsNullOrWhiteSpace(blobConnectionString))
        {
            var containerName = _config["FileUpload:AzureBlobContainer"] ?? "uploads";
            var containerClient = new BlobContainerClient(blobConnectionString, containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob, cancellationToken: cancellationToken);

            var blobClient = containerClient.GetBlobClient(uniqueName);
            var headers = new BlobHttpHeaders { ContentType = GetContentType(outputExt) };
            await using var blobStream = encodedData.AsStream();
            await blobClient.UploadAsync(blobStream, new BlobUploadOptions { HttpHeaders = headers }, cancellationToken);
            return (true, null, blobClient.Uri.ToString());
        }

        var uploadsDir = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads");
        Directory.CreateDirectory(uploadsDir);

        var fullPath = Path.Combine(uploadsDir, uniqueName);
        await using (var output = new FileStream(fullPath, FileMode.CreateNew))
        await using (var input = encodedData.AsStream())
        {
            await input.CopyToAsync(output, cancellationToken);
        }

        return (true, null, $"/uploads/{uniqueName}");
    }

    private static string GetContentType(string ext) => ext switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        ".gif" => "image/gif",
        _ => "application/octet-stream"
    };

    private static bool HasValidImageSignature(string ext, byte[] header, int bytesRead)
    {
        return ext switch
        {
            ".jpg" or ".jpeg" => bytesRead >= 3 &&
                header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => bytesRead >= 8 &&
                header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A,
            ".gif" => bytesRead >= 6 &&
                header[0] == (byte)'G' && header[1] == (byte)'I' && header[2] == (byte)'F' &&
                header[3] == (byte)'8' && (header[4] == (byte)'7' || header[4] == (byte)'9') &&
                header[5] == (byte)'a',
            ".webp" => bytesRead >= 12 &&
                header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F' &&
                header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P',
            _ => false
        };
    }
}
