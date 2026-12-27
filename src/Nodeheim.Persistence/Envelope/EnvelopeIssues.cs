using Nodeheim.Issues;

namespace Nodeheim.Persistence;

/// <summary>
/// Provides the definitions of the issues that concern the envelope of a document.
/// </summary>
internal static class EnvelopeIssues
{
    private const string Place = "document";

    /// <summary>
    /// Represents the discrepancy that a document contains a section of an unknown section name.
    /// </summary>
    /// <remarks>
    /// The section is kept and written back on save; the rest of the document is still loaded.
    /// </remarks>
    internal static readonly IssueDefinition UnknownSection =
        new(Place, "unknownSection", IssueKind.Discrepancy);

    /// <summary>
    /// Represents the discrepancy that the content of a document does not match its state ID.
    /// </summary>
    /// <remarks>
    /// The document is still loaded in full.
    /// </remarks>
    internal static readonly IssueDefinition StateIdMismatch =
        new(Place, "stateIdMismatch", IssueKind.Discrepancy);

    /// <summary>
    /// Represents the rejection that no registered document format recognizes the content of the file.
    /// </summary>
    internal static readonly IssueDefinition UnknownFormat =
        new(FormatIssues.Place, "unknownFormat", IssueKind.Rejection);

    /// <summary>
    /// Represents the discrepancy that a section contains a tree element that the format does not expect.
    /// </summary>
    /// <remarks>
    /// The tree element is not passed to the owner; the rest of the document is still loaded.
    /// </remarks>
    internal static readonly IssueDefinition UnexpectedChild =
        new(Place, "unexpectedChild", IssueKind.Discrepancy);

    /// <summary>
    /// Represents the discrepancy that the content version of a section occurs more than once, is a branch, or is
    /// not in the form <c>major.minor</c>.
    /// </summary>
    /// <remarks>
    /// The content version is not passed to the owner; the section is still read.
    /// </remarks>
    internal static readonly IssueDefinition InvalidContentVersion =
        new(Place, "invalidContentVersion", IssueKind.Discrepancy);

    /// <summary>
    /// Represents the rejection that a section does not have exactly one <c>content</c>, or has one with text.
    /// </summary>
    /// <remarks>
    /// The section gives no model; the rest of the document is still loaded.
    /// </remarks>
    internal static readonly IssueDefinition InvalidSectionStructure =
        new(Place, "invalidSectionStructure", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection that the document has a format version that is not supported.
    /// </summary>
    internal static readonly IssueDefinition UnsupportedFormatVersion =
        new(Place, "unsupportedFormatVersion", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection that the structure of the document does not match the format, such as a missing,
    /// repeated, or unexpected tree element, or a branch where a text is expected.
    /// </summary>
    internal static readonly IssueDefinition InvalidStructure =
        new(Place, "invalidStructure", IssueKind.Rejection);
}
