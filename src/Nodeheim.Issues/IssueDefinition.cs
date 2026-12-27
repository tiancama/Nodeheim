using System.Buffers;

namespace Nodeheim.Issues;

/// <summary>
/// Represents the definition of an issue, which fixes its issue code and its kind.
/// </summary>
public sealed record IssueDefinition
{
    private static readonly SearchValues<char> PlaceCharacters =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.-_");

    private static readonly SearchValues<char> CodeCharacters =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_");

    /// <summary>
    /// Initializes a new instance of the <see cref="IssueDefinition"/> class.
    /// </summary>
    /// <param name="place">
    /// The part of the issue code before the colon, usually the section name of the section. It starts with an ASCII
    /// letter or <c>_</c>, followed by ASCII letters, digits, <c>.</c>, <c>-</c> or <c>_</c>.
    /// </param>
    /// <param name="code">
    /// The part of the issue code after the colon. It starts with an ASCII letter or <c>_</c>, followed by ASCII
    /// letters, digits, <c>-</c> or <c>_</c>.
    /// </param>
    /// <param name="kind">The kind of the issue.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="place"/> or <paramref name="code"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="place"/> or <paramref name="code"/> is empty or does not follow its rule.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="kind"/> is not a defined <see cref="IssueKind"/>.
    /// </exception>
    public IssueDefinition(string place, string code, IssueKind kind)
    {
        ArgumentNullException.ThrowIfNull(place);
        ArgumentNullException.ThrowIfNull(code);
        if (!IsValidPart(place, PlaceCharacters))
            throw new ArgumentException("The place is empty or does not follow its rule.", nameof(place));

        if (!IsValidPart(code, CodeCharacters))
            throw new ArgumentException("The code is empty or does not follow its rule.", nameof(code));

        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "Only defined issue kinds are allowed.");

        Code = place + ":" + code;
        Kind = kind;
    }

    /// <summary>
    /// Gets the whole issue code, in the form <c>&lt;place&gt;:&lt;code&gt;</c>.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the kind of the issue.
    /// </summary>
    public IssueKind Kind { get; }

    private static bool IsValidPart(string part, SearchValues<char> allowed) =>
        part.Length > 0
        && (char.IsAsciiLetter(part[0]) || part[0] == '_')
        && !part.AsSpan().ContainsAnyExcept(allowed);
}
