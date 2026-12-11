namespace Nodeheim.Persistence.Documents.Adapters;

/// <summary>
/// Defines a document format, such as JSON, with its parser and its writer.
/// </summary>
public interface IDocumentFormat
{
    /// <summary>
    /// Gets the name of the document format, such as JSON.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the default file extensions of the document format, each with a leading period, such as
    /// <c>.json</c>; they serve file dialogs.
    /// </summary>
    IReadOnlyList<string> DefaultFileExtensions { get; }

    /// <summary>
    /// Gets the parser of the document format.
    /// </summary>
    IDocumentParser Parser { get; }

    /// <summary>
    /// Creates a writer of the document format that writes to the given stream.
    /// </summary>
    /// <param name="stream">The stream that receives the document; it stays open.</param>
    /// <returns>A new writer of the document format.</returns>
    IDocumentWriter CreateWriter(Stream stream);
}
