using Nodeheim.Persistence.Documents;
using Nodeheim.Persistence.Documents.Adapters;

namespace Nodeheim.Persistence.Json;

/// <summary>
/// Represents the JSON document format.
/// </summary>
public sealed class JsonFormat : IDocumentFormat
{
    /// <summary>
    /// Initializes a new instance of the <see cref="JsonFormat"/> class.
    /// </summary>
    public JsonFormat()
    {
    }

    /// <inheritdoc />
    public string Name => "JSON";

    /// <inheritdoc />
    public IReadOnlyList<string> DefaultFileExtensions { get; } = [".json"];

    /// <inheritdoc />
    public IDocumentParser Parser { get; } = new JsonDocumentParser();

    /// <inheritdoc />
    public IDocumentWriter CreateWriter(Stream stream) => new JsonDocumentWriter(stream);
}
