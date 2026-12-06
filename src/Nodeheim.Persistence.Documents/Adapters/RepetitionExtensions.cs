namespace Nodeheim.Persistence.Documents.Adapters;

/// <summary>
/// Provides methods for reading which children of an element form a repetition.
/// </summary>
public static class RepetitionExtensions
{
    /// <summary>
    /// Determines whether the children with the specified name form a repetition.
    /// </summary>
    /// <param name="parent">The element whose children are checked.</param>
    /// <param name="name">The name of the children.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="name"/> is recorded as a repetition of <paramref name="parent"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsRepetition(this TreeElement parent, string name) =>
        parent.RepetitionNames.Contains(name);
}
