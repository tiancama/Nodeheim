namespace Nodeheim.Issues;

/// <summary>
/// Represents the definition of an issue, which fixes its code and its kind.
/// </summary>
/// <param name="Code">
/// The code that identifies the issue, in the form <c>&lt;place&gt;:&lt;code&gt;</c>. A place with a dot is the
/// section name of a section; a place without a dot belongs to the engine, such as <c>format</c> or
/// <c>document</c>. Codes are compared ordinally.
/// </param>
/// <param name="Kind">The kind of the issue.</param>
public sealed record IssueDefinition(string Code, IssueKind Kind);
