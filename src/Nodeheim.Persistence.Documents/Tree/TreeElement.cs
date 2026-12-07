using System.Buffers;
using System.Collections.Frozen;
using System.Collections.ObjectModel;
using System.Xml;

namespace Nodeheim.Persistence.Documents;

/// <summary>
/// Represents an entry of the document tree, either a leaf or a branch.
/// </summary>
public sealed class TreeElement
{
    /// <summary>
    /// Represents the maximum number of levels of a document tree.
    /// </summary>
    public const int MaxLevels = 32;

    /// <summary>
    /// Represents the name of the root entry of every document.
    /// </summary>
    public const string RootName = "nodeheim";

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
    /// Gets the value of a leaf.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Gets the children of a branch.
    /// </summary>
    public IReadOnlyList<TreeElement> Children { get; }

    /// <summary>
    /// Creates a leaf.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="text">The text.</param>
    /// <returns>The leaf.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is <see langword="null"/> or empty.</exception>

    public static TreeElement CreateLeaf(string name, string text)
    {
        return new TreeElement(name, text, ReadOnlyCollection<TreeElement>.Empty, FrozenSet<string>.Empty,
            isStandIn: false);
    }

    /// <summary>
    /// Creates a branch.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="children">The children; at least one.</param>
    /// <returns>The branch.</returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="name"/> is <see langword="null"/> or empty, or <paramref name="children"/> is
    /// <see langword="null"/>, empty, or contains <see langword="null"/>, or the branch would have more than
    /// <see cref="MaxLevels"/> levels.
    /// </exception>
    public static TreeElement CreateBranch(string name, IEnumerable<TreeElement> children)
    {
        ArgumentNullException.ThrowIfNull(children);

        TreeElement[] copy = children.ToArray();
        if (copy.Length == 0)
            throw new ArgumentException("A branch requires at least one child.", nameof(children));

        if (copy.Contains(null))
            throw new ArgumentException("The children must not contain null.", nameof(children));

        return new TreeElement(name, string.Empty, Array.AsReadOnly(copy), FrozenSet<string>.Empty,
            isStandIn: false);
    }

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
    /// <paramref name="name"/> is not valid, or <paramref name="value"/> contains a character that XML 1.0 does
    /// not permit.
    /// </exception>
    public static TreeElement Leaf(string name, string value) =>
        new(name, value, ReadOnlyCollection<TreeElement>.Empty, FrozenSet<string>.Empty, isStandIn: false);

    /// <summary>
    /// Creates a repetition of leaves, one per value, for use in <see cref="Branch"/>.
    /// </summary>
    /// <param name="name">The name of the repetition and of each leaf.</param>
    /// <param name="values">The values, in their order; may be empty.</param>
    /// <returns>The repetition.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="name"/> or a value is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="name"/> is not valid, or a value contains a character that XML 1.0 does not permit.
    /// </exception>
    public static TreeElement Leaves(string name, IEnumerable<string> values) =>
        Leaves(name, values, value => value);

    /// <summary>
    /// Creates a repetition of leaves, one per item, for use in <see cref="Branch"/>.
    /// </summary>
    /// <typeparam name="T">The type of the items.</typeparam>
    /// <param name="name">The name of the repetition and of each leaf.</param>
    /// <param name="items">The items, in their order; may be empty.</param>
    /// <param name="map">The function that returns the value of the leaf for an item.</param>
    /// <returns>The repetition.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="name"/> or a mapped value is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="name"/> is not valid, or a mapped value contains a character that XML 1.0 does not permit.
    /// </exception>
    public static TreeElement Leaves<T>(string name, IEnumerable<T> items, Func<T, string> map)
    {
        TreeElement[] leaves = items.Select(item => Leaf(name, map(item))).ToArray();
        return new TreeElement(name, string.Empty, Array.AsReadOnly(leaves), FrozenSet<string>.Empty,
            isStandIn: true);
    }

    /// <summary>
    /// Creates a branch from elements and repetitions.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="elements">
    /// The elements, in their order; may be empty. Each repetition is replaced by its items, and its name is
    /// recorded as a repetition of the branch, even if it has no items.
    /// </param>
    /// <returns>The branch, or an element without children and with the value <see cref="string.Empty"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="name"/> is not valid, or the branch would have more than <see cref="MaxLevels"/> levels.
    /// </exception>
    public static TreeElement Branch(string name, params TreeElement[] elements)
    {
        List<TreeElement> children = new();
        HashSet<string> repetitionNames = new(StringComparer.Ordinal);

        foreach (TreeElement element in elements)
        {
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
    /// <typeparam name="T">The type of the items.</typeparam>
    /// <param name="name">The name of the repetition and of each branch.</param>
    /// <param name="items">The items, in their order; may be empty.</param>
    /// <param name="map">The function that returns the elements of the branch for an item.</param>
    /// <returns>The repetition.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="name"/> is not valid, or a branch would have more than <see cref="MaxLevels"/> levels.
    /// </exception>
    public static TreeElement Branches<T>(string name, IEnumerable<T> items, Func<T, IEnumerable<TreeElement>> map)
    {
        TreeElement[] branches = items.Select(item => Branch(name, map(item).ToArray())).ToArray();
        return new TreeElement(name, string.Empty, Array.AsReadOnly(branches), FrozenSet<string>.Empty,
            isStandIn: true);
    }

    /// <summary>
    /// Creates a branch, or the empty entry if there are no children.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="children">The children; may be empty.</param>
    /// <returns>
    /// A branch with <paramref name="children"/>, or a leaf with the text <see cref="string.Empty"/> if
    /// <paramref name="children"/> is empty.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="name"/> is not valid, <paramref name="children"/> is <see langword="null"/> or contains
    /// <see langword="null"/>, or the branch would have more than <see cref="MaxLevels"/> levels.
    /// </exception>
    /// <remarks>
    /// Format contract: The empty entry is a leaf with the text <see cref="string.Empty"/>. An entry without
    /// children cannot be told apart from an empty text, so <c>{}</c>, <c>""</c> and <c>null</c> in JSON,
    /// <c>&lt;x /&gt;</c> in XML and an empty repeated field all result in this entry.
    /// </remarks>
    internal static TreeElement CreateBranchOrEmpty(string name, IEnumerable<TreeElement> children)
    {
        ArgumentNullException.ThrowIfNull(children);

        TreeElement[] copy = children.ToArray();
        return copy.Length == 0 ? CreateLeaf(name, string.Empty) : CreateBranch(name, copy);
    }

    /// <summary>
    /// Determines whether a name is a valid element name.
    /// </summary>
    /// <param name="name">The name to check.</param>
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
}
