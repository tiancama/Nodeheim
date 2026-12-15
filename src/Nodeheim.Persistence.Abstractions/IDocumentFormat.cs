using System.Diagnostics.CodeAnalysis;
using Nodeheim.Persistence.Adapters;

namespace Nodeheim.Persistence;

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
    [Experimental("NODEHEIM_ADAPTERS")]
    IDocumentParser Parser { get; }

    /// <summary>
    /// Creates a writer of the document format that writes to the given stream.
    /// </summary>
    /// <param name="stream">The stream that receives the document; it stays open.</param>
    /// <returns>A new writer of the document format.</returns>
    [Experimental("NODEHEIM_ADAPTERS")]
    IDocumentWriter CreateWriter(Stream stream);

    /// <summary>
    /// Determines whether the given bytes look like a document of this document format.
    /// </summary>
    /// <remarks>
    /// The method gets all bytes of the file. It skips an optional UTF-8 byte order mark and whitespace (space, tab,
    /// line feed, carriage return), then checks the first character. It does not parse the bytes and reports no
    /// issue.
    /// </remarks>
    /// <param name="bytes">All bytes of the file.</param>
    /// <returns>
    /// <see langword="true"/> if the first character belongs to this document format; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    bool Recognizes(ReadOnlySpan<byte> bytes);
}
