namespace Nodeheim.Persistence;

/// <summary>
/// Represents a section of a document, without its section name.
/// </summary>
/// <param name="ContentVersion">
/// The content version, or <see langword="null"/> if the section has no usable one.
/// </param>
/// <param name="Content">
/// The content: a branch, or a leaf whose value is empty or only whitespace if the content has no children.
/// </param>
/// <exception cref="ArgumentNullException"><paramref name="Content"/> is <see langword="null"/>.</exception>
public sealed record Section(ContentVersion? ContentVersion, TreeElement Content)
{
    private readonly TreeElement _content = Content ?? throw new ArgumentNullException(nameof(Content));

    /// <summary>
    /// Gets or initializes the content: a branch, or a leaf whose value is empty or only whitespace if the content has
    /// no children.
    /// </summary>
    /// <exception cref="ArgumentNullException">On initialization, the value is <see langword="null"/>.</exception>
    public TreeElement Content
    {
        get => _content;
        init => _content = value ?? throw new ArgumentNullException(nameof(value));
    }
}
