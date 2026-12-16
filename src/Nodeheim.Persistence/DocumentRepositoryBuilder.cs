namespace Nodeheim.Persistence;

/// <summary>
/// Represents the builder of an <see cref="IDocumentRepository"/> from document formats, a storage, and owners.
/// </summary>
public sealed class DocumentRepositoryBuilder
{
    private readonly List<IDocumentFormat> _formats = new();
    private IDocumentStorage? _storage;
    private readonly SectionMapperRegistry _registry = new();

    /// <summary>
    /// Registers a document format.
    /// </summary>
    /// <remarks>
    /// <see cref="IDocumentRepository.Save(string, NodeheimDocument, IDocumentFormat)"/> accepts only the added
    /// object, also available from <see cref="IDocumentRepository.Formats"/>.
    /// </remarks>
    /// <param name="format">The document format to add.</param>
    /// <returns>This builder.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="format"/> or its name is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// A document format with the same name, compared without regard to case, is already registered.
    /// </exception>
    public DocumentRepositoryBuilder AddFormat(IDocumentFormat format)
    {
        ArgumentNullException.ThrowIfNull(format);
        string name = format.Name;
        if (name is null)
            throw new ArgumentNullException(nameof(format), "The name of the document format is null.");
        if (_formats.Exists(f => StringComparer.OrdinalIgnoreCase.Equals(f.Name, name)))
            throw new ArgumentException($"A document format named '{name}' is already registered.", nameof(format));

        _formats.Add(format);
        return this;
    }

    /// <summary>
    /// Sets the storage that reads and writes the bytes of documents.
    /// </summary>
    /// <param name="storage">The storage to use; it replaces a storage set before.</param>
    /// <returns>This builder.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="storage"/> is <see langword="null"/>.</exception>
    public DocumentRepositoryBuilder UseStorage(IDocumentStorage storage)
    {
        ArgumentNullException.ThrowIfNull(storage);
        _storage = storage;
        return this;
    }

    /// <summary>
    /// Registers an owner with the section mappers of its sections.
    /// </summary>
    /// <remarks>
    /// If the call throws, nothing of the owner is registered.
    /// </remarks>
    /// <param name="owner">The owner to add.</param>
    /// <returns>This builder.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="owner"/> or its name is <see langword="null"/>, or <paramref name="owner"/> adds a section
    /// mapper that is <see langword="null"/>, even if it catches the exception of
    /// <see cref="IMapperRegistration.Add{TModel}(ISectionMapper{TModel})"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The name of <paramref name="owner"/> is not a valid name or is already registered; <paramref name="owner"/>
    /// adds no section mapper; the section key of a section mapper it adds is <see langword="null"/>; or the section
    /// name of a section mapper it adds is not a valid name, is not the name of <paramref name="owner"/> followed by
    /// a dot and a local name, or is already registered or added twice by <paramref name="owner"/>.
    /// </exception>
    public DocumentRepositoryBuilder AddOwner(ISectionOwner owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        string name = owner.Name;
        OwnerRegistration registration = new();
        IReadOnlyList<IRegisteredSectionMapper> mappers;
        try
        {
            owner.RegisterMappers(registration);
        }
        finally
        {
            mappers = registration.Close();
        }

        if (registration.ReceivedNullMapper)
            throw new ArgumentNullException(nameof(owner), $"Owner '{name}': it added a section mapper that is null.");

        _registry.Add(name, mappers);
        return this;
    }

    /// <summary>
    /// Builds an <see cref="IDocumentRepository"/>.
    /// </summary>
    /// <returns>
    /// A new <see cref="IDocumentRepository"/> with the storage set and the document formats and owners registered
    /// so far.
    /// </returns>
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
