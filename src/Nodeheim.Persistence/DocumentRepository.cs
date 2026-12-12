using Nodeheim.Domain;
using Nodeheim.Issues;
using Nodeheim.Persistence.Documents;
using Nodeheim.Persistence.Documents.Adapters;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents the coordinator that loads and saves documents through a document storage and the registered
/// section mappers.
/// </summary>
internal sealed class DocumentRepository : IDocumentRepository
{
    private readonly IReadOnlyList<IDocumentFormat> _formats;
    private readonly IDocumentStorage _storage;
    private readonly IReadOnlyList<ISectionMapper> _mappers;
    private readonly Dictionary<SectionType, ISectionMapper> _mappersBySectionType;
    private readonly HashSet<SectionType> _registeredSectionTypes;
    private readonly HashSet<string> _knownSectionTypes;

    /// <summary>
    /// Initializes a new instance of the <see cref="DocumentRepository"/> class.
    /// </summary>
    /// <param name="formats">The document formats, in the order of registration.</param>
    /// <param name="storage">The storage that reads and writes the bytes of documents.</param>
    /// <param name="sectionMappers">
    /// The registered section mappers; later registrations are not taken into account.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="sectionMappers"/> is <see langword="null"/>.</exception>
    public DocumentRepository(IReadOnlyList<IDocumentFormat> formats, IDocumentStorage storage,
        SectionMapperRegistry sectionMappers)
    {
        ArgumentNullException.ThrowIfNull(sectionMappers);

        _formats = [.. formats];
        _storage = storage;
        _mappers = [.. sectionMappers.Mappers];
        _mappersBySectionType = _mappers.ToDictionary(mapper => mapper.SectionType);
        _registeredSectionTypes = [.. _mappersBySectionType.Keys];
        _knownSectionTypes = new HashSet<string>(
            _mappers.Select(mapper => mapper.SectionType.Name),
            StringComparer.Ordinal);
    }

    /// <inheritdoc />
    public IReadOnlyList<IDocumentFormat> Formats => _formats;

    /// <inheritdoc />
    public NodeheimDocument Create() => new(_registeredSectionTypes);

    /// <inheritdoc />
    public NodeheimDocument? Load(string location, IIssueCollector issues)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(issues);

        byte[] bytes = _storage.Read(location);
        return ReadDocument(bytes, issues, CancellationToken.None);
    }

    /// <inheritdoc />
    public Task<NodeheimDocument?> LoadAsync(string location, IIssueCollector issues,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(issues);

        return LoadCoreAsync(location, issues, cancellationToken);
    }

    /// <inheritdoc />
    public void Save(string location, NodeheimDocument document, IDocumentFormat format)
    {
        ValidateSave(location, document, format);

        byte[] bytes = WriteDocument(document, format, CancellationToken.None);
        _storage.Write(location, bytes);
    }

    /// <inheritdoc />
    public Task SaveAsync(string location, NodeheimDocument document, IDocumentFormat format,
        CancellationToken cancellationToken = default)
    {
        ValidateSave(location, document, format);

        return SaveCoreAsync(location, document, format, cancellationToken);
    }

    private async Task<NodeheimDocument?> LoadCoreAsync(string location, IIssueCollector issues,
        CancellationToken cancellationToken)
    {
        byte[] bytes = await _storage.ReadAsync(location, cancellationToken).ConfigureAwait(false);
        return ReadDocument(bytes, issues, cancellationToken);
    }

    private async Task SaveCoreAsync(string location, NodeheimDocument document, IDocumentFormat format,
        CancellationToken cancellationToken)
    {
        byte[] bytes = WriteDocument(document, format, cancellationToken);

        // Last point of cancellation; a write once begun is not cancelled.
        cancellationToken.ThrowIfCancellationRequested();
        await _storage.WriteAsync(location, bytes, CancellationToken.None).ConfigureAwait(false);
    }

    private NodeheimDocument? ReadDocument(byte[] bytes, IIssueCollector issues, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        List<IDocumentFormat> recognizing = [.. _formats.Where(format => format.Recognizes(bytes))];
        if (recognizing.Count == 0)
        {
            issues.Add(new Issue(EnvelopeIssues.UnknownFormat,
                "No registered document format recognizes the content of the file.", null));
            return null;
        }

        if (recognizing.Count > 1)
            throw new InvalidOperationException(
                "More than one document format recognizes the content of the file: "
                + $"{string.Join(", ", recognizing.Select(format => format.Name))}.");

        IDocumentFormat format = recognizing[0];
        TreeElement? root = format.Parser.Parse(bytes, issues);
        if (root is null) return null;

        cancellationToken.ThrowIfCancellationRequested();

        Document? document = DocumentMapper.Read(root, issues);
        if (document is null) return null;

        foreach (string sectionType in document.Sections.Keys)
        {
            if (!_knownSectionTypes.Contains(sectionType))
                issues.Add(new Issue(EnvelopeIssues.UnknownSection,
                    $"Unknown section '{sectionType}' is skipped.", $"/sections/{sectionType}"));
        }

        NodeheimDocument loaded = new(_registeredSectionTypes);

        foreach (ISectionMapper mapper in _mappers)
        {
            if (!document.Sections.TryGetValue(mapper.SectionType.Name, out DocumentSection? section))
            {
                continue;
            }

            cancellationToken.ThrowIfCancellationRequested();
            object? model = mapper.Read(section,
                new SectionIssues(mapper.SectionType, section.Content, issues));

            // Provisional until the memento keeps the sections of a mapper that fails.
            if (model is null)
                return null;

            loaded.Set(mapper.SectionType, model);
        }

        return loaded;
    }

    private void ValidateSave(string location, NodeheimDocument document, IDocumentFormat format)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(format);

        if (!_formats.Contains(format, ReferenceEqualityComparer.Instance))
            throw new ArgumentException(
                $"The document format '{format.Name}' is not one of the registered objects; pass one from {nameof(Formats)}.",
                nameof(format));

        if (document.Models.Count == 0)
            throw new ArgumentException("The document holds no model to save.", nameof(document));

        foreach (SectionType sectionType in document.Models.Keys)
        {
            if (!_mappersBySectionType.ContainsKey(sectionType))
                throw new ArgumentException(
                    $"The document holds a model of section type '{sectionType.Name}', which has no section mapper here.",
                    nameof(document));
        }
    }

    private byte[] WriteDocument(NodeheimDocument document, IDocumentFormat format,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        List<(string SectionType, ContentVersion ContentVersion, TreeElement Content)> sections = [];
        foreach ((SectionType sectionType, object model) in document.Models)
        {
            ISectionMapper mapper = _mappersBySectionType[sectionType];
            cancellationToken.ThrowIfCancellationRequested();
            TreeElement content = mapper.Write(model);
            if (content is null || content.IsStandIn)
                throw new InvalidOperationException(
                    $"Section '{mapper.SectionType.Name}': the mapper returned no content or an unresolved repetition.");

            if (DocumentMapper.ContentLevel - 1 + content.Levels > TreeElement.MaxLevels)
                throw new InvalidOperationException(
                    $"Section '{mapper.SectionType.Name}': the mapper returned content with more than "
                    + $"{TreeElement.MaxLevels - DocumentMapper.ContentLevel + 1} levels.");

            sections.Add((mapper.SectionType.Name, mapper.ContentVersion, content));
        }

        using MemoryStream buffer = new();
        DocumentMapper.Write(format.CreateWriter(buffer), sections);
        return buffer.ToArray();
    }
}
