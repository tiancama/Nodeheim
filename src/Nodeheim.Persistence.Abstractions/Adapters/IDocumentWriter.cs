using System.Diagnostics.CodeAnalysis;

namespace Nodeheim.Persistence.Adapters;

/// <summary>
/// Defines the write port, which receives a document as write calls.
/// </summary>
/// <remarks>
/// In a branch, each leaf, branch, or repetition begins with <see cref="Name"/>; the items of a repetition have no
/// name and are leaves or branches. A caller writes exactly one root element: <see cref="Name"/> followed by a
/// branch. A document format does not sort; it writes the calls in the order it receives them.
/// </remarks>
[Experimental("NODEHEIM_ADAPTERS")]
public interface IDocumentWriter
{
    /// <summary>
    /// Writes the name of the next leaf, branch, or repetition.
    /// </summary>
    /// <param name="name">The name.</param>
    void Name(string name);

    /// <summary>
    /// Writes the value of a leaf.
    /// </summary>
    /// <param name="value">The value.</param>
    void Value(string value);

    /// <summary>
    /// Writes the beginning of a branch.
    /// </summary>
    void BeginGroup();

    /// <summary>
    /// Writes the end of the innermost open branch.
    /// </summary>
    void EndGroup();

    /// <summary>
    /// Writes the beginning of a repetition.
    /// </summary>
    void BeginRepeated();

    /// <summary>
    /// Writes the end of the innermost open repetition.
    /// </summary>
    void EndRepeated();
}
