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
    /// <remarks>
    /// The owner and its section mappers are taken over together, and only if all checks pass; if the call throws,
    /// nothing of the owner is registered.
    /// </remarks>
    /// <param name="owner">The owner to add.</param>
    /// <returns>This builder, to add further registrations.</returns>
    /// <exception cref="ArgumentNullException">
    /// The name of <paramref name="owner"/>, or a section mapper that it adds, is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The name of <paramref name="owner"/> is not a valid entry name or is already registered;
    /// <paramref name="owner"/> adds no section mapper; or the section type of a section mapper it adds is not a
    /// valid entry name, has an owner part (its name up to the last dot) other than the name of
    /// <paramref name="owner"/>, or is already registered or added twice by <paramref name="owner"/>.
    /// </exception>
    public DocumentRepositoryBuilder AddOwner(IOwner owner)
    {
        string name = owner.Name;
        OwnerRegistration registration = new();
        IReadOnlyList<ISectionMapper> mappers;
        try
        {
            owner.RegisterMappers(registration);
        }
        finally
        {
            mappers = registration.Close();
        }

        _registry.Add(name, mappers);
        return this;
    }

    /// <summary>
    /// Builds the document repository.
    /// </summary>
    /// <returns>The document repository with the registrations made so far.</returns>
    public IDocumentRepository Build() => new DocumentRepository(_formats, _storage!, _registry);
}
