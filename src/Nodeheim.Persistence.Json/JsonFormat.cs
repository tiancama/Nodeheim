using System.Diagnostics.CodeAnalysis;
using Nodeheim.Persistence.Adapters;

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
    [Experimental("NODEHEIM_ADAPTERS")]
    public IDocumentParser Parser { get; } = new JsonDocumentParser();

    private static ReadOnlySpan<byte> Utf8Bom => [0xEF, 0xBB, 0xBF];

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is <see langword="null"/>.</exception>
    [Experimental("NODEHEIM_ADAPTERS")]
    public IDocumentWriter CreateWriter(Stream stream) => new JsonDocumentWriter(stream);

    /// <inheritdoc />
    public bool Recognizes(ReadOnlySpan<byte> bytes)
    {
        if (bytes.StartsWith(Utf8Bom))
            bytes = bytes[Utf8Bom.Length..];

        bytes = bytes.TrimStart(" \t\n\r"u8);
        return !bytes.IsEmpty && (bytes[0] == (byte)'{' || bytes[0] == (byte)'[');
    }
}
