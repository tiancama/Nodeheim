using System.Globalization;

namespace Nodeheim.Persistence.Documents;

/// <summary>
/// Represents the content version of a section.
/// </summary>
/// <param name="Major">The major version.</param>
/// <param name="Minor">The minor version.</param>
public readonly record struct ContentVersion(int Major, int Minor)
{
    /// <summary>
    /// Parses a content version from its text.
    /// </summary>
    /// <param name="text">The text, in the form <c>&lt;digits&gt;.&lt;digits&gt;</c>.</param>
    /// <returns>The content version.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException"><paramref name="text"/> is not in the form <c>&lt;digits&gt;.&lt;digits&gt;</c>.</exception>
    /// <exception cref="OverflowException">A part of <paramref name="text"/> is too large for an <see cref="int"/>.</exception>
    public static ContentVersion Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        string[] parts = text.Split('.');
        if (parts.Length != 2)
            throw new FormatException($"Content version '{text}': it is not in the form '<digits>.<digits>'.");

        int major = int.Parse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture);
        int minor = int.Parse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture);
        return new ContentVersion(major, minor);
    }

    /// <summary>
    /// Tries to parse a content version from its text, in the same form as <see cref="Parse"/>.
    /// </summary>
    /// <param name="text">The text, in the form <c>&lt;digits&gt;.&lt;digits&gt;</c>.</param>
    /// <param name="version">
    /// The content version if parsing succeeds; otherwise <see langword="default"/>.
    /// </param>
    /// <returns>
    /// <see langword="false"/> if <paramref name="text"/> is <see langword="null"/>, is not in the form, or a part
    /// is too large for an <see cref="int"/>; otherwise <see langword="true"/>.
    /// </returns>
    public static bool TryParse(string? text, out ContentVersion version)
    {
        version = default;

        if (text is null)
            return false;

        string[] parts = text.Split('.');
        if (parts.Length != 2)
            return false;

        if (!int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int major)
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int minor))
            return false;

        version = new ContentVersion(major, minor);
        return true;
    }

    /// <summary>
    /// Returns the text of the content version.
    /// </summary>
    /// <returns>The text, in the form <c>{Major}.{Minor}</c>.</returns>
    public override string ToString() => $"{Major}.{Minor}";
}
