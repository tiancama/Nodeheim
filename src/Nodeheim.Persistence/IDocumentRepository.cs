using Nodeheim.Issues;

namespace Nodeheim.Persistence;

/// <summary>
/// Defines the port, built by <see cref="DocumentRepositoryBuilder"/>, through which the application loads and saves
/// documents.
/// </summary>
/// <remarks>
/// Concurrent calls are allowed if the section mappers and the storage allow them. A
/// <see cref="NodeheimDocument"/> is not thread-safe.
/// </remarks>
public interface IDocumentRepository
{
    /// <summary>
    /// Gets the registered document formats, in the order of registration.
    /// </summary>
    /// <remarks>
    /// These are the objects that <see cref="Save(string, NodeheimDocument, IDocumentFormat)"/> and
    /// <see cref="SaveAsync(string, NodeheimDocument, IDocumentFormat, CancellationToken)"/> accept.
    /// </remarks>
    IReadOnlyList<IDocumentFormat> Formats { get; }

    /// <summary>
    /// Creates a new document that holds no model.
    /// </summary>
    /// <returns>The new document.</returns>
    /// <remarks>
    /// Models are attached with <see cref="NodeheimDocument.Set{TModel}(SectionKey{TModel}, TModel)"/>.
    /// </remarks>
    NodeheimDocument Create();

    /// <summary>
    /// Loads the document at the specified location.
    /// </summary>
    /// <param name="location">The location of the document, such as a file path.</param>
    /// <param name="issues">The collector that receives the issues found while loading.</param>
    /// <returns>
    /// The loaded document, or <see langword="null"/> if the document is rejected.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="location"/> or <paramref name="issues"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// More than one registered document format recognizes the bytes of the document, or a section mapper violates
    /// the contract of <see cref="ISectionMapper{TModel}.Read"/>.
    /// </exception>
    /// <exception cref="StorageException">The storage fails to read the document.</exception>
    /// <remarks>
    /// The document format is recognized from the bytes of the document, not from <paramref name="location"/>; if no
    /// registered document format recognizes them, the result is <see langword="null"/> with a rejection. Sections
    /// with an unknown section name are not read and are reported as discrepancies. A state ID that does not match
    /// the content is reported as a discrepancy, and the document is loaded in full. Each section of a registered
    /// section key that the document contains gives a model; a missing or rejected section gives none. A section that
    /// gives no model is kept, and <see cref="Save(string, NodeheimDocument, IDocumentFormat)"/> writes it back.
    /// <see langword="null"/> comes with a document rejection in <paramref name="issues"/>; a returned document may
    /// come with section rejections. The order in which sections are read is not guaranteed.
    /// </remarks>
    NodeheimDocument? Load(string location, IIssueCollector issues);

    /// <summary>
    /// Loads the document at the specified location asynchronously.
    /// </summary>
    /// <param name="location">The location of the document, such as a file path.</param>
    /// <param name="issues">The collector that receives the issues found while loading.</param>
    /// <param name="cancellationToken">The token to cancel the load.</param>
    /// <returns>
    /// A task that gives the loaded document, or <see langword="null"/> if the document is rejected.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="location"/> or <paramref name="issues"/> is <see langword="null"/>; thrown at the call.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// More than one registered document format recognizes the bytes of the document, or a section mapper violates
    /// the contract of <see cref="ISectionMapper{TModel}.Read"/>.
    /// </exception>
    /// <exception cref="StorageException">The storage fails to read the document.</exception>
    /// <exception cref="OperationCanceledException">
    /// The load is cancelled; the exception passes through unwrapped.
    /// </exception>
    /// <remarks>
    /// The document is loaded as by <see cref="Load(string, IIssueCollector)"/>. The thread on which section mappers are
    /// called is not guaranteed.
    /// </remarks>
    Task<NodeheimDocument?> LoadAsync(string location, IIssueCollector issues,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the document to the specified location.
    /// </summary>
    /// <param name="location">The location of the document, such as a file path.</param>
    /// <param name="document">The document to save.</param>
    /// <param name="format">
    /// The document format to write with; one of the objects in <see cref="Formats"/>.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="location"/>, <paramref name="document"/>, or <paramref name="format"/> is
    /// <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="format"/> is not one of the objects in <see cref="Formats"/>, even if it equals one of them;
    /// <paramref name="document"/> holds neither a model nor a section kept from loading; or
    /// <paramref name="document"/> holds a model of a section key that has no section mapper in this repository.
    /// Nothing is written then.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// A section mapper returns <see langword="null"/>, a sequence that contains <see langword="null"/>, or a tree
    /// element with too many levels; nothing is written then.
    /// </exception>
    /// <exception cref="StorageException">The storage fails to write the document.</exception>
    /// <remarks>
    /// Each model that <paramref name="document"/> holds gives its section. A section kept from loading, because it
    /// was unknown or rejected, is written back with unchanged content unless <paramref name="document"/> holds a
    /// model of the same section name. No other section is saved. The document replaces any document at
    /// <paramref name="location"/>.
    /// </remarks>
    void Save(string location, NodeheimDocument document, IDocumentFormat format);

    /// <summary>
    /// Saves the document to the specified location asynchronously.
    /// </summary>
    /// <param name="location">The location of the document, such as a file path.</param>
    /// <param name="document">The document to save.</param>
    /// <param name="format">
    /// The document format to write with; one of the objects in <see cref="Formats"/>.
    /// </param>
    /// <param name="cancellationToken">The token to cancel the save before writing begins.</param>
    /// <returns>A task that completes when the document is saved.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="location"/>, <paramref name="document"/>, or <paramref name="format"/> is
    /// <see langword="null"/>; thrown at the call.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="format"/> is not one of the objects in <see cref="Formats"/>, even if it equals one of them;
    /// <paramref name="document"/> holds neither a model nor a section kept from loading; or
    /// <paramref name="document"/> holds a model of a section key that has no section mapper in this repository.
    /// Thrown at the call; nothing is written then.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// A section mapper returns <see langword="null"/>, a sequence that contains <see langword="null"/>, or a tree
    /// element with too many levels; nothing is written then.
    /// </exception>
    /// <exception cref="StorageException">The storage fails to write the document.</exception>
    /// <exception cref="OperationCanceledException">
    /// The save is cancelled before writing begins; nothing is written then.
    /// </exception>
    /// <remarks>
    /// The document is saved as by <see cref="Save(string, NodeheimDocument, IDocumentFormat)"/>. A write once
    /// begun is not cancelled.
    /// </remarks>
    Task SaveAsync(string location, NodeheimDocument document, IDocumentFormat format,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Computes the state ID that <see cref="Save(string, NodeheimDocument, IDocumentFormat)"/> would write for the
    /// current state of the document, without saving.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <returns>The state ID.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="document"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="document"/> holds a model of a section key that has no section mapper in this repository.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// A section mapper returns <see langword="null"/>, a sequence that contains <see langword="null"/>, or a tree
    /// element with too many levels.
    /// </exception>
    /// <remarks>
    /// <paramref name="document"/> and its models must not be changed during the call. The result is comparable only
    /// with other results of <see cref="ComputeStateId(NodeheimDocument)"/>; the state ID in the file can differ from it
    /// without a change to the document. Within one run of the application, the result differs only if the content of
    /// the document differs. Parts left out on <see cref="Load(string, IIssueCollector)"/> with a discrepancy are missing
    /// in it.
    /// </remarks>
    string ComputeStateId(NodeheimDocument document);
}
