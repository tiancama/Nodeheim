using Nodeheim.Issues;

namespace Nodeheim.Persistence;

// The definitions of the issues that concern the envelope of a document.
internal static class EnvelopeIssues
{
    private const string Place = "document";

    // The discrepancy that a document contains a section of an unknown section name. The section is kept and written
    // back on save; the rest of the document is still loaded.
    internal static readonly IssueDefinition UnknownSection =
        new(Place, "unknownSection", IssueKind.Discrepancy);

    // The discrepancy that the content of a document does not match its state ID. The document is still loaded in
    // full.
    internal static readonly IssueDefinition StateIdMismatch =
        new(Place, "stateIdMismatch", IssueKind.Discrepancy);

    // The rejection that no registered document format recognizes the content of the file.
    internal static readonly IssueDefinition UnknownFormat =
        new(FormatIssues.Place, "unknownFormat", IssueKind.Rejection);

    // The discrepancy that a section contains a tree element that the format does not expect. The tree element is not
    // passed to the owner; the rest of the document is still loaded.
    internal static readonly IssueDefinition UnexpectedChild =
        new(Place, "unexpectedChild", IssueKind.Discrepancy);

    // The discrepancy that the content version of a section occurs more than once, is a branch, or is not in the form
    // major.minor. The content version is not passed to the owner; the section is still read.
    internal static readonly IssueDefinition InvalidContentVersion =
        new(Place, "invalidContentVersion", IssueKind.Discrepancy);

    // The rejection that a section does not have exactly one content, or has one with text. The section gives no
    // model; the rest of the document is still loaded.
    internal static readonly IssueDefinition InvalidSectionStructure =
        new(Place, "invalidSectionStructure", IssueKind.Rejection);

    // The rejection that the document has a format version that is not supported.
    internal static readonly IssueDefinition UnsupportedFormatVersion =
        new(Place, "unsupportedFormatVersion", IssueKind.Rejection);

    // The rejection that the structure of the document does not match the format, such as a missing, repeated, or
    // unexpected tree element, or a branch where a text is expected.
    internal static readonly IssueDefinition InvalidStructure =
        new(Place, "invalidStructure", IssueKind.Rejection);
}
