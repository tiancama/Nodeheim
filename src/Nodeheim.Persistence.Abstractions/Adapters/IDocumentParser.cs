using System.Diagnostics.CodeAnalysis;
using Nodeheim.Issues;

namespace Nodeheim.Persistence.Adapters;

/// <summary>
/// Defines a port that converts the bytes of a document into a document tree.
/// </summary>
[Experimental("NODEHEIM_ADAPTERS")]
public interface IDocumentParser
{
    /// <summary>
    /// Represents the name of the root element of every document.
    /// </summary>
    const string RootName = "nodeheim";

    /// <summary>
    /// Parses the bytes of a document.
    /// </summary>
    /// <param name="bytes">The bytes of the document.</param>
    /// <param name="issues">The collector that receives the issues found while parsing.</param>
    /// <returns>
    /// The root element, or <see langword="null"/> if the document is rejected; the rejection is added to
    /// <paramref name="issues"/>.
    /// </returns>
    /// <remarks>
    /// An implementation checks the syntax of its document format and the rules of the document tree, not the
    /// structure of the document. Format contract: An implementation whose syntax carries no name at the root uses
    /// <see cref="RootName"/>.
    /// </remarks>
    TreeElement? Parse(ReadOnlyMemory<byte> bytes, IIssueCollector issues);
}
