using System.Buffers;
using System.Collections.Frozen;
using System.Collections.ObjectModel;
using System.Xml;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents a tree element of the document tree, either a leaf or a branch.
/// </summary>
public sealed class TreeElement
{
    /// <summary>
    /// Represents the maximum number of levels of a document tree.
    /// </summary>
    public const int MaxLevels = 32;

    private static readonly SearchValues<char> NameCharacters =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.-_");

    /// <summary>
    /// The names of the children that form a repetition.
    /// </summary>
    internal readonly FrozenSet<string> RepetitionNames;

    /// <summary>
    /// Whether this element stands in for a repetition that <see cref="Branch"/> resolves into its items.
    /// </summary>
    internal readonly bool IsStandIn;

    private readonly int _height;

    private TreeElement(string name, string text, IReadOnlyList<TreeElement> children,
        FrozenSet<string> repetitionNames, bool isStandIn)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!IsValidName(name))
            throw new ArgumentException("The name is not valid.", nameof(name));

        ArgumentNullException.ThrowIfNull(text);

        if (!IsValidText(text))
            throw new ArgumentException("The text contains a character that XML 1.0 does not permit.", nameof(text));

        // A stand-in adds no level of its own: its items take its place in the parent.
        int step = isStandIn ? 0 : 1;
        int height = step;
        foreach (TreeElement child in children)
        {
            if (child.IsStandIn)
                throw new ArgumentException("A repetition must be resolved by Branch.", nameof(children));

            height = Math.Max(height, child._height + step);
        }

        if (height > MaxLevels)
            throw new ArgumentException($"The entry has more than {MaxLevels} levels.", nameof(children));

        Name = name;
        Value = text;
        Children = children;
        RepetitionNames = repetitionNames;
        IsStandIn = isStandIn;
        _height = height;
    }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the value of a leaf, or <see cref="string.Empty"/> for a branch.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Gets the children of a branch, or an empty list for a leaf.
    /// </summary>
    /// <remarks>The order of the children is not guaranteed.</remarks>
    public IReadOnlyList<TreeElement> Children { get; }

    /// <summary>
    /// Gets the number of levels of this tree element: 1 for a leaf, and 1 plus the levels of its deepest child for
    /// a branch.
    /// </summary>
    /// <remarks>
    /// A repetition from <see cref="Leaves(string, IEnumerable{string})"/>,
    /// <see cref="Leaves{T}(string, IEnumerable{T}, Func{T, string})"/>, or <see cref="Branches"/> that is not yet
    /// passed to <see cref="Branch"/> returns the levels of its items; without items, it returns 0.
    /// </remarks>
    public int Levels => _height;

    /// <summary>
    /// Creates a leaf.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="value">The value.</param>
    /// <returns>The leaf.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="name"/> or <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="name"/> is not a valid name, or <paramref name="value"/> contains a character that XML 1.0
    /// does not permit.
    /// </exception>
    public static TreeElement Leaf(string name, string value) =>
        new(name, value, ReadOnlyCollection<TreeElement>.Empty, FrozenSet<string>.Empty, isStandIn: false);

    /// <summary>
    /// Creates a repetition of leaves, one per value, for use in <see cref="Branch"/>.
    /// </summary>
    /// <param name="name">The name of the repetition and of each leaf.</param>
    /// <param name="values">The values; can be empty.</param>
    /// <returns>The repetition.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="name"/> or <paramref name="values"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="name"/> is not a valid name, or a value is <see langword="null"/> or contains a character that
    /// XML 1.0 does not permit.
    /// </exception>
    public static TreeElement Leaves(string name, IEnumerable<string> values)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(values);

        return CreateLeaves(name, values, value => value, "A value is null.", nameof(values));
    }

    /// <summary>
    /// Creates a repetition of leaves, one per item, for use in <see cref="Branch"/>.
    /// </summary>
    /// <typeparam name="T">The C# type of the items.</typeparam>
    /// <param name="name">The name of the repetition and of each leaf.</param>
    /// <param name="items">The items; can be empty.</param>
    /// <param name="map">The function that returns the value of the leaf for an item.</param>
    /// <returns>The repetition.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="name"/>, <paramref name="items"/> or <paramref name="map"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="name"/> is not a valid name, or <paramref name="map"/> returns <see langword="null"/> or a
    /// value that contains a character that XML 1.0 does not permit.
    /// </exception>
    public static TreeElement Leaves<T>(string name, IEnumerable<T> items, Func<T, string> map)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(map);

        return CreateLeaves(name, items, map, "The map function returned null.", nameof(map));
    }

    /// <summary>
    /// Creates a branch from tree elements and repetitions.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="elements">
    /// The tree elements and repetitions; can be empty. Each repetition is replaced by its items,
    /// and its name stays a repetition of the branch, even if it has no items.
    /// </param>
    /// <returns>
    /// The branch, or a tree element without children and with the value <see cref="string.Empty"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="name"/> or <paramref name="elements"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="name"/> is not a valid name, <paramref name="elements"/> contains <see langword="null"/>, or
    /// the branch would have more than <see cref="MaxLevels"/> levels.
    /// </exception>
    public static TreeElement Branch(string name, params TreeElement[] elements)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(elements);

        List<TreeElement> children = new();
        HashSet<string> repetitionNames = new(StringComparer.Ordinal);

        foreach (TreeElement element in elements)
        {
            if (element is null)
                throw new ArgumentException("An element is null.", nameof(elements));

            if (element.IsStandIn)
            {
                children.AddRange(element.Children);
                repetitionNames.Add(element.Name);
            }
            else
            {
                children.Add(element);
            }
        }

        return new TreeElement(name, string.Empty, children.AsReadOnly(),
            repetitionNames.ToFrozenSet(StringComparer.Ordinal), isStandIn: false);
    }

    /// <summary>
    /// Creates a repetition of branches, one per item, for use in <see cref="Branch"/>.
    /// </summary>
    /// <typeparam name="T">The C# type of the items.</typeparam>
    /// <param name="name">The name of the repetition and of each branch.</param>
    /// <param name="items">The items; can be empty.</param>
    /// <param name="map">The function that returns the tree elements and repetitions of the branch for an item.</param>
    /// <returns>The repetition.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="name"/>, <paramref name="items"/> or <paramref name="map"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="name"/> is not a valid name, <paramref name="map"/> returns <see langword="null"/> or a
    /// sequence that contains <see langword="null"/>, or a branch would have more than <see cref="MaxLevels"/>
    /// levels.
    /// </exception>
    public static TreeElement Branches<T>(string name, IEnumerable<T> items, Func<T, IEnumerable<TreeElement>> map)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(map);

        List<TreeElement> branches = new();
        foreach (T item in items)
        {
            IEnumerable<TreeElement> mapped = map(item)
                ?? throw new ArgumentException("The map function returned null.", nameof(map));
            TreeElement[] elements = mapped.ToArray();
            if (elements.Any(element => element is null))
                throw new ArgumentException("The map function returned a null element.", nameof(map));

            branches.Add(Branch(name, elements));
        }

        return new TreeElement(name, string.Empty, Array.AsReadOnly(branches.ToArray()), FrozenSet<string>.Empty,
            isStandIn: true);
    }

    /// <summary>
    /// Determines whether the specified name is a valid name.
    /// </summary>
    /// <param name="name">The name to check; can be <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if <paramref name="name"/> is valid; otherwise, <see langword="false"/>.</returns>
    public static bool IsValidName(string? name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        if (name.AsSpan().ContainsAnyExcept(NameCharacters)) return false;
        if (!(char.IsAsciiLetter(name[0]) || name[0] == '_')) return false;
        return !name.StartsWith("xml", StringComparison.OrdinalIgnoreCase);
    }

    internal static bool IsValidText(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            if (XmlConvert.IsXmlChar(text[i]))
                continue;

            if (i + 1 < text.Length && XmlConvert.IsXmlSurrogatePair(text[i + 1], text[i]))
            {
                i++;
                continue;
            }

            return false;
        }

        return true;
    }

    /// <summary>
    /// Returns an element with a new name and the same value, children and repetitions.
    /// </summary>
    /// <param name="name">The new name.</param>
    /// <returns>The renamed element.</returns>
    /// <exception cref="InvalidOperationException">This element is a repetition that is not yet resolved.</exception>
    internal TreeElement WithName(string name)
    {
        if (IsStandIn)
            throw new InvalidOperationException("A repetition cannot be renamed.");

        return new TreeElement(name, Value, Children, RepetitionNames, isStandIn: false);
    }

    /// <summary>
    /// Creates a repetition of leaves and reports a <see langword="null"/> value as an
    /// <see cref="ArgumentException"/> for the parameter that the caller passed.
    /// </summary>
    private static TreeElement CreateLeaves<T>(string name, IEnumerable<T> items, Func<T, string> map,
        string nullMessage, string paramName)
    {
        List<TreeElement> leaves = new();
        foreach (T item in items)
        {
            string value = map(item) ?? throw new ArgumentException(nullMessage, paramName);
            leaves.Add(Leaf(name, value));
        }

        return new TreeElement(name, string.Empty, Array.AsReadOnly(leaves.ToArray()), FrozenSet<string>.Empty,
            isStandIn: true);
    }
}
