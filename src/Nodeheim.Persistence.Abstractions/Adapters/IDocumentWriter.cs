using System.Diagnostics.CodeAnalysis;

namespace Nodeheim.Persistence.Adapters;

/// <summary>
/// Defines a port that writes a document as a sequence of names and values.
/// </summary>
/// <remarks>
/// The writer receives a document as a sequence of names, values, groups, and repeated fields. In a group, each
/// value, group, or repeated field is preceded by <see cref="Name"/>; the items of a repeated field have no name and
/// are values or groups. A caller writes exactly one root: <see cref="Name"/> followed by a group.
/// </remarks>
[Experimental("NODEHEIM_ADAPTERS")]
public interface IDocumentWriter
{
    /// <summary>
    /// Writes the name of the next value.
    /// </summary>
    /// <param name="name">The name.</param>
    void Name(string name);

    /// <summary>
    /// Writes a value.
    /// </summary>
    /// <param name="value">The value.</param>
    void Value(string value);

    /// <summary>
    /// Writes the beginning of a group.
    /// </summary>
    void BeginGroup();

    /// <summary>
    /// Writes the end of the innermost open group.
    /// </summary>
    void EndGroup();

    /// <summary>
    /// Writes the beginning of a repeated field.
    /// </summary>
    void BeginRepeated();

    /// <summary>
    /// Writes the end of the innermost open repeated field.
    /// </summary>
    void EndRepeated();
}
