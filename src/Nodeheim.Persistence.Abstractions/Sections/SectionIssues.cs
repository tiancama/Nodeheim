using System.Text;
using Nodeheim.Issues;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents the receiver to which a section mapper adds the issues of one section.
/// </summary>
public sealed class SectionIssues
{
    private readonly SectionKey _sectionKey;
    private readonly TreeElement _content;
    private readonly IIssueCollector _issues;
    private bool _hasRejection;
    private Dictionary<TreeElement, IndexEntry>? _index;

    internal SectionIssues(SectionKey sectionKey, TreeElement content, IIssueCollector issues)
    {
        ArgumentNullException.ThrowIfNull(sectionKey);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(issues);

        _sectionKey = sectionKey;
        _content = content;
        _issues = issues;
    }

    /// <summary>
    /// Gets a value indicating whether an issue of kind <see cref="IssueKind.Rejection"/> was added.
    /// </summary>
    internal bool HasRejection => _hasRejection;

    /// <summary>
    /// Adds an issue at the section.
    /// </summary>
    /// <param name="definition">The definition that supplies the issue code and the kind.</param>
    /// <param name="message">A description of the issue for developers and logs.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="definition"/> or <paramref name="message"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">A rejection was already added.</exception>
    public void Add(IssueDefinition definition, string message)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(message);
        if (_hasRejection)
            throw AfterRejection();

        Report(definition, message, SectionPath());
    }

    /// <summary>
    /// Adds an issue at a tree element of the content of the section.
    /// </summary>
    /// <param name="definition">The definition that supplies the issue code and the kind.</param>
    /// <param name="message">A description of the issue for developers and logs.</param>
    /// <param name="element">The affected tree element: the content of the section or a tree element in it.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="definition"/>, <paramref name="message"/>, or <paramref name="element"/> is
    /// <see langword="null"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="element"/> is not part of the content of the section, or a rejection was already added.
    /// </exception>
    /// <remarks>
    /// Which location <see cref="Issue.Path"/> names for a tree element that occurs more than once in the content is
    /// not guaranteed.
    /// </remarks>
    public void Add(IssueDefinition definition, string message, TreeElement element)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(element);
        if (_hasRejection)
            throw AfterRejection();

        _index ??= BuildIndex(_content);

        List<string> segments = [];
        TreeElement current = element;
        for (int step = 0; ; step++)
        {
            if (step > TreeElement.MaxLevels || !_index.TryGetValue(current, out IndexEntry entry))
                throw NotInContent();

            if (entry.Parent is null)
                break;

            segments.Add(entry.Segment!);
            current = entry.Parent;
        }

        StringBuilder path = new(SectionPath());
        path.Append("/content");
        for (int i = segments.Count - 1; i >= 0; i--)
        {
            path.Append('/').Append(segments[i]);
        }

        Report(definition, message, path.ToString());
    }

    /// <summary>
    /// Builds the index of the elements of the content, in the order of a depth-first search.
    /// </summary>
    /// <remarks>
    /// An object that occurs more than once keeps the entry of its first occurrence in that order.
    /// </remarks>
    private static Dictionary<TreeElement, IndexEntry> BuildIndex(TreeElement content)
    {
        Dictionary<TreeElement, IndexEntry> index = new(ReferenceEqualityComparer.Instance);
        index.TryAdd(content, new IndexEntry(null, null));
        AddChildren(index, content);
        return index;
    }

    private static void AddChildren(Dictionary<TreeElement, IndexEntry> index, TreeElement parent)
    {
        IReadOnlyList<TreeElement> children = parent.Children;
        if (children.Count == 0)
            return;

        Dictionary<string, int> counts = new(StringComparer.Ordinal);
        foreach (TreeElement child in children)
        {
            counts[child.Name] = counts.GetValueOrDefault(child.Name) + 1;
        }

        Dictionary<string, int> positions = new(StringComparer.Ordinal);
        foreach (TreeElement child in children)
        {
            string segment = child.Name;
            if (counts[child.Name] > 1)
            {
                int position = positions.GetValueOrDefault(child.Name) + 1;
                positions[child.Name] = position;
                segment = $"{child.Name}/{position}";
            }

            index.TryAdd(child, new IndexEntry(parent, segment));
            AddChildren(index, child);
        }
    }

    private InvalidOperationException AfterRejection() =>
        new($"A rejection was already added for section '{_sectionKey.Name}'.");

    private InvalidOperationException NotInContent() =>
        new($"The element is not part of the content of section '{_sectionKey.Name}'.");

    private string SectionPath() => $"/sections/{_sectionKey.Name}";

    private void Report(IssueDefinition definition, string message, string path)
    {
        if (definition.Kind == IssueKind.Rejection)
            _hasRejection = true;

        _issues.Add(new Issue(definition, message, path));
    }

    /// <summary>
    /// An element's parent, <see langword="null"/> for the content, and its path segment below that parent.
    /// </summary>
    private readonly record struct IndexEntry(TreeElement? Parent, string? Segment);
}
