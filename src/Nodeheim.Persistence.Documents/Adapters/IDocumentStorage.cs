namespace Nodeheim.Persistence.Documents.Adapters;

/// <summary>
/// Defines a port that reads and writes the bytes of documents at their storage locations.
/// </summary>
/// <remarks>
/// The storage knows nothing of document formats; it only moves bytes. Failures of the storage surface as
/// <see cref="StorageException"/>, which wraps the original exception; an implementation must wrap its own failures.
/// <see cref="ArgumentException"/> and <see cref="OperationCanceledException"/> are not wrapped.
/// </remarks>
public interface IDocumentStorage
{
    /// <summary>
    /// Reads the bytes of the document at the given location.
    /// </summary>
    /// <param name="location">The storage location of the document, such as a file path.</param>
    /// <returns>The bytes of the document.</returns>
    /// <exception cref="StorageException">The document cannot be read.</exception>
    byte[] Read(string location);

    /// <summary>
    /// Writes the bytes of a document to the given location, replacing the document stored there.
    /// </summary>
    /// <param name="location">The storage location of the document, such as a file path.</param>
    /// <param name="bytes">The bytes of the document.</param>
    /// <exception cref="StorageException">The document cannot be written.</exception>
    void Write(string location, byte[] bytes);
}
