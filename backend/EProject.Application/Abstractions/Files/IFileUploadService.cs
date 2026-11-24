namespace EProject.Application.Abstractions.Files;

public interface IFileUploadService
{
    Task<(bool Success, string? Error, string? Url)> SaveAsync(
        Stream stream,
        string fileName,
        long length,
        CancellationToken cancellationToken = default);
}