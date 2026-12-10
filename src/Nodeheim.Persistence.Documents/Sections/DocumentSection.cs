namespace Nodeheim.Persistence.Documents;

/// <summary>
/// Represents a named, versioned block of a document.
/// </summary>
/// <param name="ContentVersion">
/// The text of the content version as read, or <see langword="null"/> if <c>contentVersion</c> is missing, occurs
/// more than once, or is a branch. The owner checks the content version itself, for example with
/// <see cref="Documents.ContentVersion.TryParse"/>.
/// </param>
/// <param name="Content">
/// The content, or <see langword="null"/> if <c>content</c> is missing or occurs more than once.
/// </param>
public sealed record DocumentSection(string? ContentVersion, TreeElement? Content);
