namespace Nodeheim.Issues;

/// <summary>
/// Represents the definition of an issue, which fixes its issue code and its kind.
/// </summary>
/// <param name="Code">The issue code, in the form described for <see cref="Issue.Code"/>.</param>
/// <param name="Kind">The kind of the issue.</param>
/// <exception cref="ArgumentNullException"><paramref name="Code"/> is <see langword="null"/>.</exception>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="Kind"/> is not a defined <see cref="IssueKind"/>.</exception>
public sealed record IssueDefinition(string Code, IssueKind Kind)
{
    private readonly string _code = CheckCode(Code);
    private readonly IssueKind _kind = CheckKind(Kind);

    /// <summary>
    /// Gets the issue code, in the form described for <see cref="Issue.Code"/>.
    /// </summary>
    /// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
    public string Code
    {
        get => _code;
        init => _code = CheckCode(value);
    }

    /// <summary>
    /// Gets the kind of the issue.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is not a defined <see cref="IssueKind"/>.</exception>
    public IssueKind Kind
    {
        get => _kind;
        init => _kind = CheckKind(value);
    }

    private static string CheckCode(string code)
    {
        ArgumentNullException.ThrowIfNull(code, nameof(Code));
        return code;
    }

    private static IssueKind CheckKind(IssueKind kind)
    {
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(Kind), kind, "Only defined issue kinds are allowed");
        return kind;
    }
}
