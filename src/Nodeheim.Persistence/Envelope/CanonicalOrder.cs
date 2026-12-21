using System.Text;
using Nodeheim.Persistence.Adapters;

namespace Nodeheim.Persistence;

/// <summary>
/// Provides the canonical order in which a document is written and its state ID is computed.
/// </summary>
/// <remarks>
/// Format contract: The root element has the children <c>nodeheimFormat</c>, <c>stateId</c>, and <c>sections</c>
/// in this order; a section has <c>contentVersion</c>, <c>content</c>, and then any further children. Every other
/// list of children, including the sections, is sorted by one rule: by name; for the same name, a leaf before a
/// branch; leaves by their text; branches by comparing their sorted children in turn, and a branch whose children
/// are a prefix of the other's first. Names and texts are compared as UTF-8 bytes. A tree element without children
/// counts as a leaf, even if it carries repetitions. Repetitions do not take part in the comparison and are kept.
/// </remarks>
internal static class CanonicalOrder
{
    private static readonly string[] RootOrder =
        [DocumentMapper.FormatName, DocumentMapper.StateIdName, DocumentMapper.SectionsName];

    private static readonly string[] SectionOrder = [DocumentMapper.ContentVersionName, DocumentMapper.ContentName];

    private static readonly IComparer<TreeElement> ElementComparer = Comparer<TreeElement>.Create(Compare);

    /// <summary>
    /// Returns a copy of the root element of a document in canonical order, with its repetitions kept.
    /// </summary>
    internal static TreeElement OrderDocument(TreeElement root)
    {
        ArgumentNullException.ThrowIfNull(root);

        return Rebuild(root, OrderFixed(root.Children, RootOrder, OrderRootChild));
    }

    /// <summary>
    /// Compares two names by their UTF-8 bytes.
    /// </summary>
    internal static int CompareNames(string x, string y) => CompareUtf8(x, y);

    private static TreeElement OrderRootChild(TreeElement child) =>
        child.Name == DocumentMapper.SectionsName
            ? Rebuild(child, Sort(child.Children.Select(OrderSection)))
            : Order(child);

    private static TreeElement OrderSection(TreeElement section) =>
        Rebuild(section, OrderFixed(section.Children, SectionOrder, Order));

    private static TreeElement Order(TreeElement element) =>
        Rebuild(element, Sort(element.Children.Select(Order)));

    /// <summary>
    /// Puts the children with the fixed names first, in that order, and sorts all other children by the rule.
    /// </summary>
    private static List<TreeElement> OrderFixed(IReadOnlyList<TreeElement> children, string[] fixedNames,
        Func<TreeElement, TreeElement> orderFixedChild)
    {
        List<TreeElement> ordered = [];
        foreach (string name in fixedNames)
        {
            ordered.AddRange(Sort(children.Where(child => child.Name == name).Select(orderFixedChild)));
        }

        ordered.AddRange(Sort(children.Where(child => !fixedNames.Contains(child.Name)).Select(Order)));
        return ordered;
    }

    /// <summary>
    /// Sorts tree elements by the rule; elements that compare as equal keep their order.
    /// </summary>
    private static List<TreeElement> Sort(IEnumerable<TreeElement> elements) => elements.Order(ElementComparer).ToList();

    private static int Compare(TreeElement? x, TreeElement? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;

        int result = CompareUtf8(x.Name, y.Name);
        if (result != 0)
            return result;

        bool xIsLeaf = x.Children.Count == 0;
        bool yIsLeaf = y.Children.Count == 0;
        if (xIsLeaf != yIsLeaf)
            return xIsLeaf ? -1 : 1;

        if (xIsLeaf)
            return CompareUtf8(x.Value, y.Value);

        int count = Math.Min(x.Children.Count, y.Children.Count);
        for (int i = 0; i < count; i++)
        {
            result = Compare(x.Children[i], y.Children[i]);
            if (result != 0)
                return result;
        }

        return x.Children.Count.CompareTo(y.Children.Count);
    }

    private static int CompareUtf8(string x, string y) =>
        Encoding.UTF8.GetBytes(x).AsSpan().SequenceCompareTo(Encoding.UTF8.GetBytes(y));

    /// <summary>
    /// Builds a tree element with the given children in their order and the repetitions of the original.
    /// </summary>
    private static TreeElement Rebuild(TreeElement element, IReadOnlyList<TreeElement> children)
    {
        IReadOnlyList<string> repetitionNames = element.GetRepetitionNames();
        if (children.Count == 0 && repetitionNames.Count == 0)
            return element;

        List<TreeElement> elements = [];
        int start = 0;
        while (start < children.Count)
        {
            string name = children[start].Name;
            int end = start + 1;
            while (end < children.Count && children[end].Name == name)
            {
                end++;
            }

            IEnumerable<TreeElement> group = children.Skip(start).Take(end - start);
            if (element.IsRepetition(name))
            {
                elements.Add(TreeElement.CreateRepetition(name, group));
            }
            else
            {
                elements.AddRange(group);
            }

            start = end;
        }

        foreach (string name in repetitionNames)
        {
            if (!children.Any(child => child.Name == name))
            {
                elements.Add(TreeElement.CreateRepetition(name, []));
            }
        }

        return TreeElement.Branch(element.Name, elements.ToArray());
    }
}
