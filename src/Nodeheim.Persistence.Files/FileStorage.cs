namespace Nodeheim.Persistence.Files;

/// <summary>
/// Represents a storage that keeps the bytes of each document in a file.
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
    /// <exception cref="ArgumentException">
    /// <see cref="File.ReadAllBytes(string)"/> rejects <paramref name="location"/> as a path, for example when it is
    /// empty.
    /// </exception>
    /// <remarks>
    /// <see cref="IOException"/> and the exceptions derived from it, <see cref="UnauthorizedAccessException"/>, and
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
    /// <exception cref="ArgumentException">
    /// <see cref="File.WriteAllBytes(string, byte[])"/> rejects <paramref name="location"/> as a path, for example
    /// when it is empty.
    /// </exception>
    /// <remarks>
    /// <see cref="IOException"/> and the exceptions derived from it, <see cref="UnauthorizedAccessException"/>, and
    /// <see cref="NotSupportedException"/> are wrapped in <see cref="StorageException"/>. That a failed write leaves
    /// the previous document intact is not guaranteed.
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
    /// <exception cref="ArgumentException">
    /// <see cref="File.ReadAllBytesAsync(string, CancellationToken)"/> rejects <paramref name="location"/> as a
    /// path, for example when it is empty.
    /// </exception>
    /// <remarks>
    /// <see cref="IOException"/> and the exceptions derived from it, <see cref="UnauthorizedAccessException"/>, and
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

    /// <summary>
    /// Writes the bytes of a document to the specified location asynchronously, replacing any document there.
    /// </summary>
    /// <param name="location">The location of the document, such as a file path.</param>
    /// <param name="bytes">The bytes of the document.</param>
    /// <param name="cancellationToken">The token to cancel the write before it begins.</param>
    /// <returns>A task that completes when the document is written.</returns>
    /// <exception cref="StorageException">The document cannot be written.</exception>
    /// <exception cref="OperationCanceledException">The write is cancelled before it begins.</exception>
    /// <exception cref="ArgumentException">
    /// <see cref="File.WriteAllBytesAsync(string, byte[], CancellationToken)"/> rejects <paramref name="location"/>
    /// as a path, for example when it is empty.
    /// </exception>
    /// <remarks>
    /// A write once begun is not cancelled. <see cref="IOException"/> and the exceptions derived from it,
    /// <see cref="UnauthorizedAccessException"/>, and <see cref="NotSupportedException"/> are wrapped in
    /// <see cref="StorageException"/>. That a failed write leaves the previous document intact is not guaranteed.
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
