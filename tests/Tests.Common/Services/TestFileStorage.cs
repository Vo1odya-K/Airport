using System.Collections.Concurrent;
using Application.Common.Interfaces;

namespace Tests.Common.Services;

public class TestFileStorage : IFileStorage
{
    private readonly ConcurrentDictionary<string, byte[]> _files = new();

    public IReadOnlyDictionary<string, byte[]> Files
        => _files;

    public async Task Save(
        string path,
        Stream content,
        CancellationToken cancellationToken)
    {
        using var memoryStream = new MemoryStream();

        await content.CopyToAsync(
            memoryStream,
            cancellationToken);

        if (!_files.TryAdd(path, memoryStream.ToArray()))
        {
            throw new IOException(
                $"File '{path}' already exists.");
        }
    }

    public Task Delete(
        string path,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _files.TryRemove(path, out _);

        return Task.CompletedTask;
    }

    public void Clear()
    {
        _files.Clear();
    }
}