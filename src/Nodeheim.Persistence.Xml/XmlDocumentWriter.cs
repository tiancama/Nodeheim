using System.Text;
using System.Xml;
using Nodeheim.Persistence.Adapters;

namespace Nodeheim.Persistence;

// A writer for documents in XML.
//
// Format contract: Each value is written as an XML element named after its field, in the Nodeheim namespace as the
// default namespace without a prefix; each value of a repeated field becomes an XML element with the name of the
// field. Text is escaped, without CDATA, and a carriage return is written as &#xD;. An empty text, a group without
// fields, and a group whose repeated fields have no values are written as <x />. The output starts with an XML
// declaration and is UTF-8 without a byte order mark, indented by two spaces, with LF as line ending and a final LF.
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
