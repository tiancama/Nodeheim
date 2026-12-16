namespace Nodeheim.Issues;

/// <summary>
/// Represents an issue found while loading, with its location.
/// </summary>
public sealed record Issue
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Issue"/> class.
    /// </summary>
    /// <param name="definition">The definition that supplies <see cref="Code"/> and <see cref="Kind"/>.</param>
    /// <param name="message">A description of the issue for developers and logs.</param>
    /// <param name="path">
    /// The location of the affected tree element, in the form described for <see cref="Path"/>, or
    /// <see langword="null"/> if the issue has no location.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="definition"/> or <paramref name="message"/> is <see langword="null"/>.
    /// </exception>
    public Issue(IssueDefinition definition, string message, string? path)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(message);
        Code = definition.Code;
        Kind = definition.Kind;
        Message = message;
        Path = path;
    }

    /// <summary>
    /// Gets the issue code, in the form <c>&lt;place&gt;:&lt;code&gt;</c>, such as <c>engine.graph:invalidItem</c>.
    /// </summary>
    /// <remarks>
    /// A place with a dot is the section name of a section; a place without a dot belongs to the engine, such as
    /// <c>format</c> or <c>document</c>. Issue codes are compared ordinally.
    /// </remarks>
    public string Code { get; }

    /// <summary>
    /// Gets the kind of the issue, such as <see cref="IssueKind.Rejection"/>.
    /// </summary>
    public IssueKind Kind { get; }

    /// <summary>
    /// Gets a description of the issue for developers and logs.
    /// </summary>
    /// <remarks>The wording is not guaranteed.</remarks>
    public string Message { get; }

    /// <summary>
    /// Gets the location of the affected tree element in the document tree, or <see langword="null"/> if the issue
    /// has no location.
    /// </summary>
    /// <remarks>
    /// <see langword="null"/> is possible for an issue of a document format or its parser, and if no document format
    /// recognizes the document. Otherwise, <see cref="string.Empty"/> is the root element; below it, the path contains
    /// the names of the tree elements, each preceded by <c>/</c>. The path is the same in JSON and XML. The path of
    /// every issue of a section starts with the path of that section. For a missing tree element, the path names that
    /// tree element or its parent.
    /// </remarks>
    public string? Path { get; }
}
