using System.Diagnostics.CodeAnalysis;

namespace Nodeheim.Persistence.Adapters;

/// <summary>
/// Defines a receiver of the build steps of a document tree.
/// </summary>
/// <remarks>
/// Each tree element is built as <see cref="BeginEntry"/>, then its value or its children in their order, then
/// <see cref="EndEntry"/>. A caller builds exactly one root element.
/// </remarks>
[Experimental("NODEHEIM_ADAPTERS")]
public interface IDocumentEntryBuilder
{
    /// <summary>
    /// Begins a tree element.
    /// </summary>
    /// <param name="name">The name.</param>
    void BeginEntry(string name);

    /// <summary>
    /// Sets the value of the innermost open tree element.
    /// </summary>
    /// <param name="text">The value.</param>
    void Text(string text);

    /// <summary>
    /// Ends the innermost open tree element.
    /// </summary>
    void EndEntry();
}
