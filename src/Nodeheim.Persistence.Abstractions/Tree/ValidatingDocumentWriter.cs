using Nodeheim.Persistence.Adapters;

namespace Nodeheim.Persistence;

// A writer that checks each write call and forwards it to another writer. The order of the calls is checked through
// DocumentWriterProtocol; names, texts, and levels by the same rules as on load. Each call is checked before it is
// forwarded, so the inner writer never receives an invalid call. An invalid call throws; nothing is reported to an
// issue collector.
internal sealed class ValidatingDocumentWriter : IDocumentWriter
{
    private readonly IDocumentWriter _inner;
    private readonly DocumentWriterProtocol _protocol = new();

    public ValidatingDocumentWriter(IDocumentWriter inner)
    {
        ArgumentNullException.ThrowIfNull(inner);

        _inner = inner;
    }

    public void Name(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (!TreeElement.IsValidName(name))
            throw new ArgumentException($"The name '{name}' is not valid.", nameof(name));

        _protocol.Name(name);
        _inner.Name(name);
    }

    public void Value(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (!TreeElement.IsValidText(value))
            throw new ArgumentException("The text contains a character that XML 1.0 does not permit.", nameof(value));

        EnsureWithinMaxLevels();
        _ = _protocol.Value();
        _inner.Value(value);
    }

    public void BeginGroup()
    {
        EnsureWithinMaxLevels();
        _ = _protocol.BeginGroup();
        _inner.BeginGroup();
    }

    public void EndGroup()
    {
        _protocol.EndGroup();
        _inner.EndGroup();
    }

    public void BeginRepeated()
    {
        _protocol.BeginRepeated();
        _inner.BeginRepeated();
    }

    public void EndRepeated()
    {
        _protocol.EndRepeated();
        _inner.EndRepeated();
    }

    private void EnsureWithinMaxLevels()
    {
        // A new value lies one level below the innermost open group; the root lies on level 1.
        if (_protocol.OpenGroupCount + 1 > TreeElement.MaxLevels)
            throw new InvalidOperationException($"The value would lie below level {TreeElement.MaxLevels}.");
    }
}
