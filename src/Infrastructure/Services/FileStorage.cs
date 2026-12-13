using Application.Common.Interfaces;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class FileStorage(
    IOptions<ApplicationSettings> settings) : IFileStorage
{
    private readonly string _rootPath = Path.GetFullPath(
        settings.Value.UploadsPath);

    public async Task Save(
        string path,
        Stream content,
        CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(_rootPath, path);

        var directory = Path.GetDirectoryName(fullPath)!;

        Directory.CreateDirectory(directory);

        await using var fileStream = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None);

        await content.CopyToAsync(
            fileStream,
            cancellationToken);
    }

    public Task Delete(
        string path,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var fullPath = Path.Combine(_rootPath, path);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}