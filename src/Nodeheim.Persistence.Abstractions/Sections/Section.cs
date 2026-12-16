namespace Nodeheim.Persistence;

/// <summary>
/// Represents a section of a document, without its section name.
/// </summary>
/// <param name="ContentVersion">
/// The content version, or <see langword="null"/> if the section has no usable one.
/// </param>
/// <param name="Content">
/// The content, or <see langword="null"/> if the section has no usable one.
/// </param>
public sealed record Section(ContentVersion? ContentVersion, TreeElement? Content);
