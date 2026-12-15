namespace Nodeheim.Issues;

/// <summary>
/// Represents the definition of an issue, which fixes its issue code and its kind.
/// </summary>
/// <param name="Code">The issue code, in the form described for <see cref="Issue.Code"/>.</param>
/// <param name="Kind">The kind of the issue.</param>
public sealed record IssueDefinition(string Code, IssueKind Kind);
