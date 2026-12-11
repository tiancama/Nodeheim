using Nodeheim.Persistence.Documents;
using Nodeheim.Persistence.Documents.Adapters;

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
    public IDocumentParser Parser { get; } = new XmlDocumentParser();

    /// <inheritdoc />
    public IDocumentWriter CreateWriter(Stream stream) => new XmlDocumentWriter(stream);
}
