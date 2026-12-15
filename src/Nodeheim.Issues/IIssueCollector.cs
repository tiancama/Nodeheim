namespace Nodeheim.Issues;

/// <summary>
/// Defines a receiver for the issues that a stage reports.
/// </summary>
public interface IIssueCollector
{
    /// <summary>
    /// Adds an <see cref="Issue"/>.
    /// </summary>
    /// <param name="issue">The issue to add; not <see langword="null"/>.</param>
    void Add(Issue issue);
}
