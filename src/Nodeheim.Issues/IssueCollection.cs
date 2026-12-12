using System.Collections;

namespace Nodeheim.Issues;

/// <summary>
/// Represents a read-only collection of the collected issues that is also an <see cref="IIssueCollector"/>;
/// it yields the issues in the order in which they were added.
/// </summary>
public sealed class IssueCollection : IIssueCollector, IReadOnlyCollection<Issue>
{
    private readonly List<Issue> _issues = new();

    /// <inheritdoc />
    public int Count => _issues.Count;

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="issue"/> is <see langword="null"/>.</exception>
    public void Add(Issue issue)
    {
        ArgumentNullException.ThrowIfNull(issue);
        _issues.Add(issue);
    }

    /// <inheritdoc />
    public IEnumerator<Issue> GetEnumerator() => _issues.GetEnumerator();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
