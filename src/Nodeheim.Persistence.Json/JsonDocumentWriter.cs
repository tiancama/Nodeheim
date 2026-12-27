using System.Text.Encodings.Web;
using System.Text.Json;
using Nodeheim.Persistence.Adapters;

namespace Nodeheim.Persistence;

// A writer for documents in JSON.
//
// The writer detects the end of the document when the root group is closed. It then flushes its output, writes the
// final LF, and releases its resources; it does not close the stream.
internal sealed class JsonDocumentWriter : IDocumentWriter
{
    private static readonly JsonWriterOptions WriterOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Indented = true,
        IndentCharacter = ' ',
        IndentSize = 2,
        NewLine = "\n",
    };

    private readonly Stream _stream;
    private readonly Utf8JsonWriter _json;
    private int _depth;

    // The stream stays open.
    public JsonDocumentWriter(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        _stream = stream;
        _json = new Utf8JsonWriter(stream, WriterOptions);
    }

    public void Name(string name)
    {
        if (_depth == 0) return;

        _json.WritePropertyName(name);
    }

    public void Value(string value) => _json.WriteStringValue(value);

    public void BeginGroup()
    {
        _json.WriteStartObject();
        _depth++;
    }

    public void EndGroup()
    {
        _json.WriteEndObject();
        _depth--;

        if (_depth == 0)
            Complete();
    }

    public void BeginRepeated() => _json.WriteStartArray();

    public void EndRepeated() => _json.WriteEndArray();

    private void Complete()
    {
        _json.Flush();
        _json.Dispose();
        _stream.WriteByte((byte)'\n');
    }
}
