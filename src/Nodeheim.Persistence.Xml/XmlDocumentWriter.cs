using System.Text;
using System.Xml;
using Nodeheim.Persistence.Adapters;

namespace Nodeheim.Persistence;

// A writer for documents in XML.
//
// The writer detects the end of the document when the root group is closed. It then releases its XmlWriter, which
// flushes the output, and writes the final LF; it does not close the stream.
internal sealed class XmlDocumentWriter : IDocumentWriter
{
    private static readonly XmlWriterSettings WriterSettings = new()
    {
        Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
        Indent = true,
        IndentChars = "  ",
        NewLineChars = "\n",
        NewLineHandling = NewLineHandling.Entitize,
        CloseOutput = false,
    };

    private readonly Stream _stream;
    private readonly XmlWriter _xml;
    private readonly DocumentWriterProtocol _protocol = new();

    // The stream stays open.
    public XmlDocumentWriter(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        _stream = stream;
        _xml = XmlWriter.Create(stream, WriterSettings);
    }

    public void Name(string name) => _protocol.Name(name);

    public void Value(string value)
    {
        string name = _protocol.Value();
        _xml.WriteStartElement(name, XmlNamespaces.Nodeheim);

        // An empty string counts as content for XmlWriter and would give <x></x> instead of <x />.
        if (value.Length > 0)
            _xml.WriteString(value);

        _xml.WriteEndElement();
    }

    public void BeginGroup()
    {
        bool isRoot = _protocol.OpenGroupCount == 0;
        string name = _protocol.BeginGroup();

        if (isRoot)
            _xml.WriteStartDocument();

        _xml.WriteStartElement(name, XmlNamespaces.Nodeheim);
    }

    public void EndGroup()
    {
        _protocol.EndGroup();
        _xml.WriteEndElement();

        if (_protocol.OpenGroupCount == 0)
            Complete();
    }

    public void BeginRepeated() => _protocol.BeginRepeated();

    public void EndRepeated() => _protocol.EndRepeated();

    private void Complete()
    {
        _xml.Flush();
        _xml.Dispose();
        _stream.WriteByte((byte)'\n');
    }
}
