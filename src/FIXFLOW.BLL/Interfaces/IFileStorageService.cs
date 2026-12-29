namespace FIXFLOW.BLL.Interfaces;

public interface IFileStorageService
{
    Task SaveAsync(
        Stream fileStream,
        string storageKey,
        CancellationToken cancellationToken = default);

    Task<Stream?> OpenReadAsync(
        string storageKey,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string storageKey,
        CancellationToken cancellationToken = default);
}