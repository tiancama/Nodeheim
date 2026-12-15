namespace Nodeheim.Persistence;

/// <summary>
/// Represents a section of a document, without its section name.
/// </summary>
/// <param name="ContentVersion">
/// The content version, or <see langword="null"/> if <c>contentVersion</c> is missing, occurs more than once, is a
/// branch, or is not in the form <c>major.minor</c>.
/// </param>
/// <param name="Content">
/// The content, or <see langword="null"/> if <c>content</c> is missing or occurs more than once.
/// </param>
public sealed record Section(ContentVersion? ContentVersion, TreeElement? Content);
