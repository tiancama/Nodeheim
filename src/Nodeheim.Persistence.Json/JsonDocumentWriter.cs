using System.Text.Encodings.Web;
using System.Text.Json;
using Nodeheim.Persistence.Adapters;

namespace Nodeheim.Persistence;

// A writer for documents in JSON.
//
// Format contract: The root group is written as an object without a name. A group is written as an object, a repeated
// field as an array regardless of the number of values, and a text as a string. The output is UTF-8 without a byte
// order mark, indented by two spaces, with LF as line ending and a final LF.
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
