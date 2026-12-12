using Nodeheim.Persistence.Documents;
using Nodeheim.Persistence.Documents.Adapters;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents a builder that composes the document repository from document formats, a storage, and the owners
/// registered with it.
/// </summary>
public sealed class DocumentRepositoryBuilder
{
    private readonly List<IDocumentFormat> _formats = new();
    private IDocumentStorage? _storage;
    private readonly SectionMapperRegistry _registry = new();

    /// <summary>
    /// Adds a document format.
    /// </summary>
    /// <remarks>
    /// <see cref="IDocumentRepository.Save(string, NodeheimDocument, IDocumentFormat)"/> accepts only the added
    /// object: keep it to pass it there, or get it from <see cref="IDocumentRepository.Formats"/>, for example
    /// <c>Formats.OfType&lt;JsonFormat&gt;().Single()</c>.
    /// </remarks>
    /// <param name="format">The document format to add.</param>
    /// <returns>This builder, to add further registrations.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="format"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// A document format with the same name, compared without regard to case, is already registered.
    /// </exception>
    public DocumentRepositoryBuilder AddFormat(IDocumentFormat format)
    {
        ArgumentNullException.ThrowIfNull(format);
        if (_formats.Exists(f => StringComparer.OrdinalIgnoreCase.Equals(f.Name, format.Name)))
            throw new ArgumentException($"A document format named '{format.Name}' is already registered.", nameof(format));

        _formats.Add(format);
        return this;
    }

    /// <summary>
    /// Sets the storage that reads and writes the bytes of documents.
    /// </summary>
    /// <param name="storage">The storage to use; it replaces a storage set before.</param>
    /// <returns>This builder, to add further registrations.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="storage"/> is <see langword="null"/>.</exception>
    public DocumentRepositoryBuilder UseStorage(IDocumentStorage storage)
    {
        ArgumentNullException.ThrowIfNull(storage);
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
    /// <paramref name="owner"/>, its name, or a section mapper that it adds is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The name of <paramref name="owner"/> is not a valid tree element name or is already registered;
    /// <paramref name="owner"/> adds no section mapper; or the section type of a section mapper it adds is not a
    /// valid tree element name, has an owner part (its name up to the last dot) other than the name of
    /// <paramref name="owner"/>, or is already registered or added twice by <paramref name="owner"/>.
    /// </exception>
    public DocumentRepositoryBuilder AddOwner(IOwner owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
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
    /// <exception cref="InvalidOperationException">
    /// No storage is set, no document format is added, or no owner is added.
    /// </exception>
    public IDocumentRepository Build()
    {
        List<string> missing = new();
        if (_storage is null)
        {
            missing.Add("no storage is set");
        }

        if (_formats.Count == 0)
        {
            missing.Add("no document format is added");
        }

        if (_registry.Mappers.Count == 0)
        {
            missing.Add("no owner is added");
        }

        if (missing.Count > 0)
            throw new InvalidOperationException($"The document repository cannot be built: {string.Join("; ", missing)}.");

        return new DocumentRepository(_formats, _storage!, _registry);
    }
}
