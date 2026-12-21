using System.Collections.ObjectModel;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents a document with its state id and the tree element of each section.
/// </summary>
/// <remarks>
/// Format contract: Sections are keyed by name, such as <c>engine.graph</c>. Names are compared ordinally.
/// </remarks>
internal sealed class Document
{
    public Document(string stateId, IReadOnlyDictionary<string, TreeElement> sections)
    {
        ArgumentNullException.ThrowIfNull(stateId);
        ArgumentNullException.ThrowIfNull(sections);

        StateId = stateId;
        Sections = new ReadOnlyDictionary<string, TreeElement>(
            new Dictionary<string, TreeElement>(sections, StringComparer.Ordinal));
    }

    public string StateId { get; }

    public IReadOnlyDictionary<string, TreeElement> Sections { get; }
}
