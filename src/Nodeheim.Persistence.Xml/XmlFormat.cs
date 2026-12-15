using System.Diagnostics.CodeAnalysis;
using Nodeheim.Persistence.Adapters;

namespace Nodeheim.Persistence.Xml;

/// <summary>
/// Represents the XML document format.
/// </summary>
public sealed class XmlFormat : IDocumentFormat
{
    /// <summary>
    /// Initializes a new instance of the <see cref="XmlFormat"/> class.
    /// </summary>
    public XmlFormat()
    {
    }

    /// <inheritdoc />
    public string Name => "XML";

    /// <inheritdoc />
    public IReadOnlyList<string> DefaultFileExtensions { get; } = [".xml"];

    /// <inheritdoc />
    [Experimental("NODEHEIM_ADAPTERS")]
    public IDocumentParser Parser { get; } = new XmlDocumentParser();

    private static ReadOnlySpan<byte> Utf8Bom => [0xEF, 0xBB, 0xBF];

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is <see langword="null"/>.</exception>
    [Experimental("NODEHEIM_ADAPTERS")]
    public IDocumentWriter CreateWriter(Stream stream) => new XmlDocumentWriter(stream);

    /// <inheritdoc />
    public bool Recognizes(ReadOnlySpan<byte> bytes)
    {
        if (bytes.StartsWith(Utf8Bom))
            bytes = bytes[Utf8Bom.Length..];

        bytes = bytes.TrimStart(" \t\n\r"u8);
        return !bytes.IsEmpty && bytes[0] == (byte)'<';
    }
}
