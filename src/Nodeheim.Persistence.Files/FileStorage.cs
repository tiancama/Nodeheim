using Nodeheim.Persistence.Documents;
using Nodeheim.Persistence.Documents.Adapters;

namespace Nodeheim.Persistence.Files;

/// <summary>
/// Represents a storage that reads and writes documents as files.
/// </summary>
public sealed class FileStorage : IDocumentStorage
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FileStorage"/> class.
    /// </summary>
    public FileStorage()
    {
    }

    /// <inheritdoc />
    /// <remarks>
    /// <see cref="IOException"/> and its derived types, <see cref="UnauthorizedAccessException"/> and
    /// <see cref="NotSupportedException"/> are wrapped in <see cref="StorageException"/>.
    /// </remarks>
    public byte[] Read(string location)
    {
        try
        {
            return File.ReadAllBytes(location);
        }
        catch (Exception exception) when (IsStorageFailure(exception))
        {
            throw new StorageException($"The document at '{location}' cannot be read.", exception);
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// <see cref="IOException"/> and its derived types, <see cref="UnauthorizedAccessException"/> and
    /// <see cref="NotSupportedException"/> are wrapped in <see cref="StorageException"/>.
    /// </remarks>
    public void Write(string location, byte[] bytes)
    {
        try
        {
            File.WriteAllBytes(location, bytes);
        }
        catch (Exception exception) when (IsStorageFailure(exception))
        {
            throw new StorageException($"The document at '{location}' cannot be written.", exception);
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// <see cref="IOException"/> and its derived types, <see cref="UnauthorizedAccessException"/> and
    /// <see cref="NotSupportedException"/> are wrapped in <see cref="StorageException"/>.
    /// </remarks>
    public async Task<byte[]> ReadAsync(string location, CancellationToken cancellationToken = default)
    {
        try
        {
            return await File.ReadAllBytesAsync(location, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (IsStorageFailure(exception))
        {
            throw new StorageException($"The document at '{location}' cannot be read.", exception);
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// <see cref="IOException"/> and its derived types, <see cref="UnauthorizedAccessException"/> and
    /// <see cref="NotSupportedException"/> are wrapped in <see cref="StorageException"/>.
    /// </remarks>
    public async Task WriteAsync(string location, byte[] bytes, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            await File.WriteAllBytesAsync(location, bytes).ConfigureAwait(false);
        }
        catch (Exception exception) when (IsStorageFailure(exception))
        {
            throw new StorageException($"The document at '{location}' cannot be written.", exception);
        }
    }

    private static bool IsStorageFailure(Exception exception) =>
        exception is IOException or UnauthorizedAccessException or NotSupportedException;
}
