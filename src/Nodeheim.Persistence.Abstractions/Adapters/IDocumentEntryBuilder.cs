using System.Diagnostics.CodeAnalysis;

namespace Nodeheim.Persistence.Adapters;

/// <summary>
/// Defines a receiver for the tree elements of a document tree, reported in document order.
/// </summary>
/// <remarks>
/// A tree element is reported as <see cref="BeginEntry"/>, followed by its text or its children, and the matching
/// <see cref="EndEntry"/>. A caller reports exactly one root element.
/// </remarks>
[Experimental("NODEHEIM_ADAPTERS")]
public interface IDocumentEntryBuilder
{
    /// <summary>
    /// Reports the beginning of a tree element.
    /// </summary>
    /// <param name="name">The name.</param>
    void BeginEntry(string name);

    /// <summary>
    /// Reports the text of the innermost open tree element.
    /// </summary>
    /// <param name="text">The text.</param>
    void Text(string text);

    /// <summary>
    /// Reports the end of the innermost open tree element.
    /// </summary>
    void EndEntry();
}
