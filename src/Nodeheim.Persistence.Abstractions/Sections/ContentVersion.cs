using System.Globalization;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents the content version of a section.
/// </summary>
/// <param name="Major">The major version.</param>
/// <param name="Minor">The minor version.</param>
public readonly record struct ContentVersion(int Major, int Minor)
{
    /// <summary>
    /// Tries to parse a content version from its text.
    /// </summary>
    /// <param name="text">The text, in the form <c>&lt;digits&gt;.&lt;digits&gt;</c>.</param>
    /// <param name="version">
    /// The content version if parsing succeeds; otherwise <see langword="default"/>.
    /// </param>
    /// <returns>
    /// <see langword="false"/> if <paramref name="text"/> is <see langword="null"/>, is not in the form, or a part
    /// is too large for an <see cref="int"/>; otherwise <see langword="true"/>.
    /// </returns>
    internal static bool TryParse(string? text, out ContentVersion version)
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
