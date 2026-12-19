using System.Buffers;

namespace Nodeheim.Persistence;

/// <summary>
/// Provides methods that read the children of a tree element.
/// </summary>
/// <remarks>
/// The methods report no issue; a mismatch shows only in the return value. Each method looks only at the children
/// of the tree element it is called on, not further down. Names are compared ordinally. A tree element whose value
/// is empty or consists only of whitespace (space, tab, line feed, carriage return) counts as having no children.
/// The order of the returned children, values, and names is not guaranteed.
/// </remarks>
public static class TreeElementExtensions
{
    private static readonly SearchValues<char> Whitespace = SearchValues.Create(" \t\n\r");

    /// <summary>
    /// Gets the only child with the specified name.
    /// </summary>
    /// <param name="element">The tree element whose children are searched.</param>
    /// <param name="name">The name of the child.</param>
    /// <returns>
    /// The child, or <see langword="null"/> if <paramref name="element"/> has no child or more than one child with
    /// the name <paramref name="name"/>, or has a value that is not only whitespace.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element"/> or <paramref name="name"/> is <see langword="null"/>.
    /// </exception>
    public static TreeElement? GetElement(this TreeElement element, string name)
    {
        IReadOnlyList<TreeElement>? elements = element.GetElements(name);
        return elements is { Count: 1 } ? elements[0] : null;
    }

    /// <summary>
    /// Gets the children with the specified name.
    /// </summary>
    /// <param name="element">The tree element whose children are read.</param>
    /// <param name="name">The name of the children.</param>
    /// <returns>
    /// The children with the name <paramref name="name"/>, possibly none; or <see langword="null"/> if
    /// <paramref name="element"/> has a value that is not only whitespace.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element"/> or <paramref name="name"/> is <see langword="null"/>.
    /// </exception>
    public static IReadOnlyList<TreeElement>? GetElements(this TreeElement element, string name)
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(name);

        if (!HasChildrenOrNone(element))
            return null;

        return element.Children.Where(child => child.Name == name).ToArray();
    }

    /// <summary>
    /// Gets the value of the only child with the specified name.
    /// </summary>
    /// <param name="element">The tree element whose children are searched.</param>
    /// <param name="name">The name of the child.</param>
    /// <returns>
    /// The value, unchanged; or <see langword="null"/> if <paramref name="element"/> has no child or more than one
    /// child with the name <paramref name="name"/>, that child has children, or <paramref name="element"/> has a
    /// value that is not only whitespace.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element"/> or <paramref name="name"/> is <see langword="null"/>.
    /// </exception>
    public static string? GetValue(this TreeElement element, string name)
    {
        IReadOnlyList<string>? values = element.GetValues(name);
        return values is { Count: 1 } ? values[0] : null;
    }

    /// <summary>
    /// Gets the values of the children with the specified name.
    /// </summary>
    /// <param name="element">The tree element whose children are read.</param>
    /// <param name="name">The name of the children.</param>
    /// <returns>
    /// The values, unchanged, possibly none; or <see langword="null"/> if a child with the name
    /// <paramref name="name"/> has children, or <paramref name="element"/> has a value that is not only whitespace.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element"/> or <paramref name="name"/> is <see langword="null"/>.
    /// </exception>
    public static IReadOnlyList<string>? GetValues(this TreeElement element, string name)
    {
        IReadOnlyList<TreeElement>? elements = element.GetElements(name);
        if (elements is null || elements.Any(child => child.Children.Count > 0))
            return null;

        return elements.Select(child => child.Value).ToArray();
    }

    /// <summary>
    /// Gets the names of the children, each once.
    /// </summary>
    /// <param name="element">The tree element whose children are read.</param>
    /// <returns>
    /// The names, possibly none; or <see langword="null"/> if <paramref name="element"/> has a value that is not
    /// only whitespace.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<string>? GetNames(this TreeElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!HasChildrenOrNone(element))
            return null;

        return element.Children.Select(child => child.Name).Distinct(StringComparer.Ordinal).ToArray();
    }

    private static bool HasChildrenOrNone(TreeElement element) =>
        element.Children.Count > 0 || !element.Value.AsSpan().ContainsAnyExcept(Whitespace);
}
