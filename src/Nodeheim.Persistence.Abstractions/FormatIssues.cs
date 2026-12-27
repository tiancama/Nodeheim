using Nodeheim.Issues;

namespace Nodeheim.Persistence;

/// <summary>
/// Provides definitions of issues whose issue code has the place <c>format</c>.
/// </summary>
/// <remarks>
/// New issue codes can be added. The issue code <c>format:unknownFormat</c> has no definition here.
/// </remarks>
public static class FormatIssues
{
    /// <summary>
    /// The place of the issue codes of document formats.
    /// </summary>
    internal const string Place = "format";

    /// <summary>
    /// Represents the rejection that the bytes do not follow the syntax of the document format, such as JSON or XML.
    /// </summary>
    public static readonly IssueDefinition InvalidSyntax = new(Place, "invalidSyntax", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection that a name or value contains a character that is not permitted, such as a
    /// character that XML 1.0 does not permit.
    /// </summary>
    public static readonly IssueDefinition InvalidCharacter = new(Place, "invalidCharacter", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection that the document tree has more than <see cref="TreeElement.MaxLevels"/> levels.
    /// </summary>
    public static readonly IssueDefinition MaxLevelsExceeded = new(Place, "maxLevelsExceeded", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection that a JSON object contains the same name more than once.
    /// </summary>
    public static readonly IssueDefinition DuplicateKey = new(Place, "duplicateKey", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection that an XML element contains both child XML elements and text that is not only
    /// whitespace.
    /// </summary>
    public static readonly IssueDefinition ValueAndChildren = new(Place, "valueAndChildren", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection that a JSON array cannot be mapped to the document tree, because it is not the value
    /// of a property.
    /// </summary>
    public static readonly IssueDefinition UnmappableArray = new(Place, "unmappableArray", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection that the bytes are not a Nodeheim document.
    /// </summary>
    public static readonly IssueDefinition NotNodeheimDocument =
        new(Place, "notNodeheimDocument", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection, for XML only, that an XML element below <c>nodeheim</c> lies outside the Nodeheim
    /// namespace.
    /// </summary>
    public static readonly IssueDefinition ForeignNamespace = new(Place, "foreignNamespace", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection that the bytes of a document are not valid UTF-8, or that the XML declaration
    /// names an encoding other than UTF-8.
    /// </summary>
    public static readonly IssueDefinition InvalidEncoding = new(Place, "invalidEncoding", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection that the name of a tree element is not a valid name.
    /// </summary>
    public static readonly IssueDefinition InvalidName = new(Place, "invalidName", IssueKind.Rejection);
}
