using System.Diagnostics.CodeAnalysis;

namespace Nodeheim.Persistence.Adapters;

/// <summary>
/// Provides methods that read which children of a tree element form a repetition.
/// </summary>
[Experimental("NODEHEIM_ADAPTERS")]
public static class RepetitionExtensions
{
    /// <summary>
    /// Determines whether the children with the specified name form a repetition.
    /// </summary>
    /// <param name="parent">The tree element whose children are checked.</param>
    /// <param name="name">The name of the children.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="name"/> was built as a repetition of <paramref name="parent"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="parent"/> or <paramref name="name"/> is <see langword="null"/>.
    /// </exception>
    public static bool IsRepetition(this TreeElement parent, string name)
    {
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(name);

        return parent.RepetitionNames.Contains(name);
    }

    /// <summary>
    /// Returns the names of the children that form a repetition.
    /// </summary>
    /// <param name="parent">The tree element whose repetitions are returned.</param>
    /// <returns>
    /// The names built as repetitions of <paramref name="parent"/>, including those without children, in ordinal
    /// order.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="parent"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> GetRepetitionNames(this TreeElement parent)
    {
        ArgumentNullException.ThrowIfNull(parent);

        return parent.RepetitionNames.Order(StringComparer.Ordinal).ToArray();
    }
}
