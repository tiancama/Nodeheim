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
    private int _openRepetitions;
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

    /// <summary>
    /// Gets a value that indicates whether the builder has reported a rejection.
    /// </summary>
    public bool HasRejection => _hasFailed;

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// The root element is already complete, the innermost open tree element already has a value, or
    /// <paramref name="name"/> differs from the name of the innermost open repetition.
    /// </exception>
    public void BeginEntry(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (_hasFailed) return;

        if (_root is not null)
            throw new InvalidOperationException("The root entry is already complete.");

        if (_frames.TryPeek(out Frame? parent) && parent.Text is not null)
            throw new InvalidOperationException("The open entry already has text.");

        if (parent is { IsRepetition: true } && !string.Equals(parent.Name, name, StringComparison.Ordinal))
            throw new InvalidOperationException("An item of a repetition must have the name of the repetition.");

        if (!TreeElement.IsValidName(name))
        {
            Fail(FormatIssues.InvalidName, "A name is not valid.");
            return;
        }

        // A repetition adds no level of its own: its items take its place in the parent.
        int depth = _frames.Count - _openRepetitions;

        if (depth >= TreeElement.MaxLevels)
        {
            Fail(FormatIssues.MaxLevelsExceeded,
                $"The document tree has more than {TreeElement.MaxLevels} levels.");
            return;
        }

        _frames.Push(new Frame(Intern(name), isRepetition: false));
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// No tree element is open, a repetition is open in the innermost open tree element, or the innermost open tree
    /// element already has a value or children.
    /// </exception>
    public void Text(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (_hasFailed) return;

        if (!_frames.TryPeek(out Frame? frame))
            throw new InvalidOperationException("No entry is open.");

        if (frame.IsRepetition)
            throw new InvalidOperationException("A repetition is open.");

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
    /// <exception cref="InvalidOperationException">
    /// No tree element is open, or a repetition is open in the innermost open tree element.
    /// </exception>
    public void EndEntry()
    {
        if (_hasFailed) return;

        if (!_frames.TryPeek(out Frame? frame))
            throw new InvalidOperationException("No entry is open.");

        if (frame.IsRepetition)
            throw new InvalidOperationException("A repetition is still open.");

        _frames.Pop();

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

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// No tree element is open, a repetition is open in the innermost open tree element, or the innermost open tree
    /// element already has a value.
    /// </exception>
    public void BeginRepeated(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (_hasFailed) return;

        if (!_frames.TryPeek(out Frame? parent))
            throw new InvalidOperationException("No entry is open.");

        if (parent.IsRepetition)
            throw new InvalidOperationException("A repetition is already open.");

        if (parent.Text is not null)
            throw new InvalidOperationException("The open entry already has text.");

        if (!TreeElement.IsValidName(name))
        {
            Fail(FormatIssues.InvalidName, "A name is not valid.");
            return;
        }

        _frames.Push(new Frame(Intern(name), isRepetition: true));
        _openRepetitions++;
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">No repetition is open in the innermost open tree element.</exception>
    public void EndRepeated()
    {
        if (_hasFailed) return;

        if (!_frames.TryPeek(out Frame? frame) || !frame.IsRepetition)
            throw new InvalidOperationException("No repetition is open.");

        _frames.Pop();
        _openRepetitions--;

        // A repetition is only begun inside an open entry, so a parent exists.
        _frames.Peek().Children.Add(TreeElement.CreateRepetition(frame.Name, frame.Children));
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

    /// <summary>
    /// Returns the instance of the name that the tree elements built so far share.
    /// </summary>
    private string Intern(string name)
    {
        if (_names.TryGetValue(name, out string? shared))
            return shared;

        _names.Add(name);
        return name;
    }

    private sealed class Frame
    {
        public Frame(string name, bool isRepetition)
        {
            Name = name;
            IsRepetition = isRepetition;
        }

        public List<TreeElement> Children { get; } = new();

        public bool IsRepetition { get; }
        public string Name { get; }
        public string? Text { get; set; }
    }
}
