using System.Collections.ObjectModel;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents a document with its state id and its sections.
/// </summary>
/// <remarks>
/// Format contract: Sections are keyed by name, such as <c>engine.graph</c>. Names are compared ordinally.
/// </remarks>
internal sealed class Document
{
    public Document(string stateId, IReadOnlyDictionary<string, Section> sections)
    {
        ArgumentNullException.ThrowIfNull(stateId);
        ArgumentNullException.ThrowIfNull(sections);

        StateId = stateId;
        Sections = new ReadOnlyDictionary<string, Section>(
            new Dictionary<string, Section>(sections, StringComparer.Ordinal));
    }

    public string StateId { get; }

    public IReadOnlyDictionary<string, Section> Sections { get; }
}
