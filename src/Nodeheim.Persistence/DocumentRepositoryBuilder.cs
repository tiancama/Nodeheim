using Nodeheim.Persistence.Documents;
using Nodeheim.Persistence.Documents.Adapters;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents a builder that composes the document repository from document formats, a storage, and the owners
/// registered with it.
/// </summary>
public sealed class DocumentRepositoryBuilder
{
    private readonly List<DocumentFormat> _formats = new();
    private IDocumentStorage? _storage;
    private readonly SectionMapperRegistry _registry = new();

    /// <summary>
    /// Adds a document format.
    /// </summary>
    /// <param name="format">The document format to add.</param>
    /// <returns>This builder, to add further registrations.</returns>
    public DocumentRepositoryBuilder AddFormat(DocumentFormat format)
    {
        _formats.Add(format);
        return this;
    }

    /// <summary>
    /// Sets the storage that reads and writes the bytes of documents.
    /// </summary>
    /// <param name="storage">The storage to use; it replaces a storage set before.</param>
    /// <returns>This builder, to add further registrations.</returns>
    public DocumentRepositoryBuilder UseStorage(IDocumentStorage storage)
    {
        _storage = storage;
        return this;
    }

    /// <summary>
    /// Adds an owner, which registers the section mappers of its sections.
    /// </summary>
    /// <param name="owner">The owner to add.</param>
    /// <returns>This builder, to add further registrations.</returns>
    /// <exception cref="ArgumentNullException">The name of <paramref name="owner"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// The name of <paramref name="owner"/> is not a valid entry name or is already registered; or a section mapper
    /// that <paramref name="owner"/> adds is rejected as described for <see cref="IMapperRegistration.Add{TModel}"/>.
    /// </exception>
    public DocumentRepositoryBuilder AddOwner(IOwner owner)
    {
        OwnerRegistration registration = _registry.Register(owner.Name);
        owner.RegisterMappers(registration);
        return this;
    }

    /// <summary>
    /// Builds the document repository.
    /// </summary>
    /// <returns>The document repository with the registrations made so far.</returns>
    public IDocumentRepository Build() => new DocumentRepository(_formats, _storage!, _registry);
}
