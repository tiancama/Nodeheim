namespace Nodeheim.Persistence;

/// <summary>
/// Defines a storage, which reads and writes the bytes of documents.
/// </summary>
/// <remarks>
/// An implementation reports environment errors as <see cref="StorageException"/>, with the original exception as
/// <see cref="Exception.InnerException"/>. It lets <see cref="ArgumentException"/> and
/// <see cref="OperationCanceledException"/> pass unchanged. It holds no mutable state, since a repository can use it
/// concurrently.
/// </remarks>
public interface IDocumentStorage
{
    /// <summary>
    /// Reads the bytes of the document at the specified location.
    /// </summary>
    /// <param name="location">The location of the document, such as a file path.</param>
    /// <returns>The bytes of the document.</returns>
    /// <exception cref="StorageException">The document cannot be read.</exception>
    byte[] Read(string location);

    /// <summary>
    /// Writes the bytes of a document to the specified location, replacing any document there.
    /// </summary>
    /// <param name="location">The location of the document, such as a file path.</param>
    /// <param name="bytes">The bytes of the document.</param>
    /// <exception cref="StorageException">The document cannot be written.</exception>
    void Write(string location, byte[] bytes);

    /// <summary>
    /// Reads the bytes of the document at the specified location asynchronously.
    /// </summary>
    /// <param name="location">The location of the document, such as a file path.</param>
    /// <param name="cancellationToken">The token to cancel the read.</param>
    /// <returns>A task that gives the bytes of the document.</returns>
    /// <exception cref="StorageException">The document cannot be read.</exception>
    /// <exception cref="OperationCanceledException">The read is cancelled.</exception>
    Task<byte[]> ReadAsync(string location, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes the bytes of a document to the specified location asynchronously, replacing any document there.
    /// </summary>
    /// <param name="location">The location of the document, such as a file path.</param>
    /// <param name="bytes">The bytes of the document.</param>
    /// <param name="cancellationToken">The token to cancel the write before it begins.</param>
    /// <returns>A task that completes when the document is written.</returns>
    /// <exception cref="StorageException">The document cannot be written.</exception>
    /// <exception cref="OperationCanceledException">The write is cancelled before it begins.</exception>
    /// <remarks>
    /// A write once begun is not cancelled.
    /// </remarks>
    Task WriteAsync(string location, byte[] bytes, CancellationToken cancellationToken = default);
}
