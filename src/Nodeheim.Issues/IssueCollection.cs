using System.Collections;

namespace Nodeheim.Issues;

/// <summary>
/// Represents an <see cref="IIssueCollector"/> that yields the issues in the order in which they were added.
/// </summary>
/// <remarks>
/// The behaviour of an enumeration during which issues are added is not guaranteed.
/// </remarks>
public sealed class IssueCollection : IIssueCollector, IReadOnlyCollection<Issue>
{
    private readonly List<Issue> _issues = new();

    /// <inheritdoc />
    public int Count => _issues.Count;

    /// <inheritdoc />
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
