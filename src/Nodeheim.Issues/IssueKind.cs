namespace Nodeheim.Issues;

/// <summary>
/// Specifies the kind of an issue.
/// </summary>
/// <remarks>
/// New kinds may be added.
/// </remarks>
public enum IssueKind
{
    /// <summary>
    /// The data is not accepted because of its content, including syntax errors.
    /// </summary>
    Rejection,

    /// <summary>
    /// The data deviates in a way that does not prevent loading; the affected part is not processed.
    /// </summary>
    Discrepancy,
}
