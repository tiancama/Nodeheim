using System.Diagnostics.CodeAnalysis;
using Nodeheim.Issues;

namespace Nodeheim.Persistence.Adapters;

/// <summary>
/// Represents an <see cref="IDocumentEntryBuilder"/> that builds a document tree from the build steps.
/// </summary>
/// <remarks>
/// After a rejection, the build steps have no effect; only a <see langword="null"/> argument still throws.
/// </remarks>
[Experimental("NODEHEIM_ADAPTERS")]
public sealed class DocumentEntryBuilder : IDocumentEntryBuilder
{
    private TreeElement? _root;
    private readonly IIssueCollector _issues;
    private readonly Stack<Frame> _frames = new();
    private readonly HashSet<string> _names = new(StringComparer.Ordinal);
    private bool _hasFailed;

    /// <summary>
    /// Initializes a new instance of the <see cref="DocumentEntryBuilder"/> class.
    /// </summary>
    /// <param name="issues">The collector that receives the rejection.</param>
    /// <exception cref="ArgumentNullException"><paramref name="issues"/> is <see langword="null"/>.</exception>
    public DocumentEntryBuilder(IIssueCollector issues)
    {
        ArgumentNullException.ThrowIfNull(issues);

        _issues = issues;
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// The root element is already complete, or the innermost open tree element already has a value.
    /// </exception>
    public void BeginEntry(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (_hasFailed) return;

        if (_root is not null)
            throw new InvalidOperationException("The root entry is already complete.");

        if (_frames.TryPeek(out Frame? parent) && parent.Text is not null)
            throw new InvalidOperationException("The open entry already has text.");

        if (!TreeElement.IsValidName(name))
        {
            Fail(FormatIssues.InvalidName, "A name is not valid.");
            return;
        }

        int depth = _frames.Count;

        if (depth >= TreeElement.MaxLevels)
        {
            Fail(FormatIssues.MaxLevelsExceeded,
                $"The document tree has more than {TreeElement.MaxLevels} levels.");
            return;
        }

        if (!_names.TryGetValue(name, out string? shared))
        {
            _names.Add(name);
            shared = name;
        }

        _frames.Push(new Frame(shared));
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// No tree element is open, or the innermost open tree element already has a value or children.
    /// </exception>
    public void Text(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (_hasFailed) return;

        if (!_frames.TryPeek(out Frame? frame))
            throw new InvalidOperationException("No entry is open.");

        if (frame.Text is not null)
            throw new InvalidOperationException("The open entry already has text.");

        if (frame.Children.Count > 0)
            throw new InvalidOperationException("The open entry already has children.");

        if (!TreeElement.IsValidText(text))
        {
            Fail(FormatIssues.InvalidCharacter,
                "A text contains a character that XML 1.0 does not permit.");
            return;
        }

        frame.Text = text;
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">No tree element is open.</exception>
    public void EndEntry()
    {
        if (_hasFailed) return;

        if (!_frames.TryPop(out Frame? frame))
            throw new InvalidOperationException("No entry is open.");

        TreeElement entry = frame.Text is not null
            ? TreeElement.Leaf(frame.Name, frame.Text)
            : TreeElement.Branch(frame.Name, frame.Children.ToArray());

        if (_frames.TryPeek(out Frame? parent))
        {
            parent.Children.Add(entry);
        }
        else
        {
            _root = entry;
        }
    }

    /// <summary>
    /// Returns the root element.
    /// </summary>
    /// <returns>
    /// The root element, or <see langword="null"/> if the document tree is rejected.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// The document tree is neither complete nor rejected.
    /// </exception>
    public TreeElement? GetResult()
    {
        if (_hasFailed) return null;

        if (_root is null)
            throw new InvalidOperationException("The root entry is not complete.");

        return _root;
    }

    private void Fail(IssueDefinition definition, string message)
    {
        _issues.Add(new Issue(definition, message, null));
        _hasFailed = true;
    }

    private sealed class Frame
    {
        public Frame(string name)
        {
            Name = name;
        }

        public List<TreeElement> Children { get; } = new();

        public string Name { get; }
        public string? Text { get; set; }
    }
}
