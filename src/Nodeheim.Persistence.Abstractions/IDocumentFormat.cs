using System.Diagnostics.CodeAnalysis;
using Nodeheim.Persistence.Adapters;

namespace Nodeheim.Persistence;

/// <summary>
/// Defines a document format, such as JSON, with its parser and its writer.
/// </summary>
/// <remarks>Implementations hold no mutable state; a repository can use them concurrently.</remarks>
public interface IDocumentFormat
{
    /// <summary>
    /// Gets the name of the document format, such as JSON.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the default file extensions of the document format, each with a leading period, such as
    /// <c>.json</c>.
    /// </summary>
    IReadOnlyList<string> DefaultFileExtensions { get; }

    /// <summary>
    /// Gets the parser of the document format.
    /// </summary>
    [Experimental("NODEHEIM_ADAPTERS")]
    IDocumentParser Parser { get; }

    /// <summary>
    /// Creates a writer of the document format that writes to the specified stream.
    /// </summary>
    /// <param name="stream">The stream that receives the document; it stays open.</param>
    /// <returns>A new writer of the document format.</returns>
    [Experimental("NODEHEIM_ADAPTERS")]
    IDocumentWriter CreateWriter(Stream stream);

    /// <summary>Determines whether the specified bytes belong to this document format.</summary>
    /// <param name="bytes">All bytes of the document; can be empty.</param>
    /// <returns><see langword="true"/> if the bytes belong to this document format, even if its parser rejects them; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Implementations do not throw for any bytes. If more than one registered document format recognizes the same bytes, loading fails.</remarks>
    bool Recognizes(ReadOnlySpan<byte> bytes);
}
