using Nodeheim.Issues;

namespace Nodeheim.Persistence;

/// <summary>
/// Provides the definitions of the issues that concern the envelope of a document.
/// </summary>
internal static class EnvelopeIssues
{
    /// <summary>
    /// Represents the discrepancy that a document contains a section of an unknown section name.
    /// </summary>
    /// <remarks>
    /// The section is skipped; the rest of the document is still loaded.
    /// </remarks>
    internal static readonly IssueDefinition UnknownSection =
        new("document:unknownSection", IssueKind.Discrepancy);

    /// <summary>
    /// Represents the rejection that no registered document format recognizes the content of the file.
    /// </summary>
    internal static readonly IssueDefinition UnknownFormat =
        new("format:unknownFormat", IssueKind.Rejection);

    /// <summary>
    /// Represents the discrepancy that a section contains a tree element that the format does not expect.
    /// </summary>
    /// <remarks>
    /// The tree element is left out; the rest of the document is still loaded.
    /// </remarks>
    internal static readonly IssueDefinition UnexpectedChild =
        new("document:unexpectedChild", IssueKind.Discrepancy);

    /// <summary>
    /// Represents the rejection that the document has a format version that is not supported.
    /// </summary>
    internal static readonly IssueDefinition UnsupportedFormatVersion =
        new("document:unsupportedFormatVersion", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection that the structure of the document does not match the format, such as a missing,
    /// repeated, or unexpected tree element, or a branch where a text is expected.
    /// </summary>
    internal static readonly IssueDefinition InvalidStructure =
        new("document:invalidStructure", IssueKind.Rejection);
}
