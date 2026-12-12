namespace Nodeheim.Issues;

/// <summary>
/// Represents an issue that a stage reports, together with its location.
/// </summary>
public sealed record Issue
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Issue"/> record.
    /// </summary>
    /// <param name="definition">The definition that supplies the code and the kind.</param>
    /// <param name="message">A description of the issue for developers and logs.</param>
    /// <param name="path">
    /// The location of the affected element, as described for <see cref="Path"/>, or <see langword="null"/> if the
    /// issue has no location.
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
    /// Gets the code that identifies the issue, in the form <c>&lt;place&gt;:&lt;code&gt;</c>, such as
    /// <c>engine.graph:invalidItem</c> or <c>format:invalidSyntax</c>.
    /// </summary>
    /// <remarks>
    /// A place with a dot is the section name of a section; a place without a dot belongs to the engine, such as
    /// <c>format</c> or <c>document</c>. Codes are compared ordinally.
    /// </remarks>
    public string Code { get; }

    /// <summary>
    /// Gets the kind of the issue.
    /// </summary>
    public IssueKind Kind { get; }

    /// <summary>
    /// Gets a description of the issue for developers and logs.
    /// </summary>
    public string Message { get; }

    /// <summary>
    /// Gets the location of the affected element in the document tree, or <see langword="null"/> if the issue has
    /// no location.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <see cref="string.Empty"/> is the root element. Otherwise the path consists of the names below the root
    /// element down to the element, each preceded by <c>/</c>. A name that occurs more than once among its siblings is
    /// followed by its position among the siblings of that name, counted from 1, such as
    /// <c>/sections/engine.graph/content/nodes/id/3</c>; a single <c>id</c> under <c>nodes</c> gives
    /// <c>/sections/engine.graph/content/nodes/id</c>.
    /// </para>
    /// <para>
    /// The path is formed from the document tree alone, so it is the same for every document format. It is not a
    /// JSON Pointer.
    /// </para>
    /// </remarks>
    public string? Path { get; }
}
