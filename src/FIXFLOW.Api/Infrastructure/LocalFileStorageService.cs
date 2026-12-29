using FIXFLOW.BLL.Interfaces;

namespace FIXFLOW.Api.Infrastructure;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;

    public LocalFileStorageService(IWebHostEnvironment environment)
    {
        _rootPath = Path.Combine(
            environment.ContentRootPath,
            "App_Data",
            "Uploads");

        Directory.CreateDirectory(_rootPath);
    }

    public async Task SaveAsync(
        Stream fileStream,
        string storageKey,
        CancellationToken cancellationToken = default)
    {
        var path = GetSafePath(storageKey);

        Directory.CreateDirectory(
            Path.GetDirectoryName(path)!);

        await using var destination = new FileStream(
            path,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            81920,
            useAsync: true);

        await fileStream.CopyToAsync(
            destination, cancellationToken);
    }

    public Task<Stream?> OpenReadAsync(
        string storageKey,
        CancellationToken cancellationToken = default)
    {
        var path = GetSafePath(storageKey);

        if (!File.Exists(path))
            return Task.FromResult<Stream?>(null);

        Stream stream = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            81920,
            useAsync: true);

        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(
        string storageKey,
        CancellationToken cancellationToken = default)
    {
        var path = GetSafePath(storageKey);

        if (File.Exists(path))
            File.Delete(path);

        return Task.CompletedTask;
    }

    private string GetSafePath(string storageKey)
    {
        var relativePath = storageKey.Replace(
            '/', Path.DirectorySeparatorChar);

        var fullPath = Path.GetFullPath(
            Path.Combine(_rootPath, relativePath));

        var rootPrefix = _rootPath.EndsWith(
            Path.DirectorySeparatorChar)
            ? _rootPath
            : _rootPath + Path.DirectorySeparatorChar;

        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        if (!fullPath.StartsWith(rootPrefix, comparison))
            throw new InvalidOperationException(
                "Invalid storage path.");

        return fullPath;
    }
}