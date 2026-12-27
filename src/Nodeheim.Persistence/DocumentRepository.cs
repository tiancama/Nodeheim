using Nodeheim.Domain;
using Nodeheim.Issues;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents the coordinator that loads and saves documents through a document storage and the registered
/// section mappers.
/// </summary>
internal sealed class DocumentRepository : IDocumentRepository
{
    private readonly IReadOnlyList<IDocumentFormat> _formats;
    private readonly IDocumentStorage _storage;
    private readonly IReadOnlyList<IRegisteredSectionMapper> _mappers;
    private readonly Dictionary<SectionKey, IRegisteredSectionMapper> _mappersBySectionKey;
    private readonly HashSet<SectionKey> _registeredSectionKeys;
    private readonly Dictionary<string, IRegisteredSectionMapper> _mappersBySectionName;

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
        _mappersBySectionKey = _mappers.ToDictionary(mapper => mapper.SectionKey);
        _registeredSectionKeys = [.. _mappersBySectionKey.Keys];
        _mappersBySectionName = _mappers.ToDictionary(mapper => mapper.SectionKey.Name, StringComparer.Ordinal);
    }

    /// <inheritdoc />
    public IReadOnlyList<IDocumentFormat> Formats => _formats;

    /// <inheritdoc />
    public NodeheimDocument Create() => new(_registeredSectionKeys);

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

    /// <inheritdoc />
    public string ComputeStateId(NodeheimDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        ValidateModels(document);

        return DocumentMapper.ComputeStateId(BuildSections(document, CancellationToken.None));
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

        IReadOnlyDictionary<string, TreeElement>? sections = DocumentMapper.Read(root, issues);
        if (sections is null) return null;

        NodeheimDocument loaded = new(_registeredSectionKeys);

        // A section that gives no model is kept, so that saving writes it back; the rest is still loaded.
        foreach ((string sectionName, TreeElement sectionEntry) in sections)
        {
            if (!_mappersBySectionName.TryGetValue(sectionName, out IRegisteredSectionMapper? mapper))
            {
                issues.Add(new Issue(EnvelopeIssues.UnknownSection,
                    $"Unknown section '{sectionName}' is kept.", $"/sections/{sectionName}"));
                loaded.Keep(sectionEntry);
                continue;
            }

            Section? section = DocumentMapper.ReadSection(sectionEntry, issues);
            if (section is null)
            {
                loaded.Keep(sectionEntry);
                continue;
            }

            cancellationToken.ThrowIfCancellationRequested();
            object? model = mapper.Read(section,
                new SectionIssues(mapper.SectionKey, section.Content, issues));
            if (model is null)
            {
                loaded.Keep(sectionEntry);
                continue;
            }

            loaded.Set(mapper.SectionKey, model);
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

        if (document.Models.Count == 0 && document.KeptSections.Count == 0)
            throw new ArgumentException("The document holds neither a model nor a kept section.", nameof(document));

        ValidateModels(document);
    }

    private void ValidateModels(NodeheimDocument document)
    {
        foreach (SectionKey sectionKey in document.Models.Keys)
        {
            if (!_mappersBySectionKey.ContainsKey(sectionKey))
                throw new ArgumentException(
                    $"The document holds a model of section key '{sectionKey.Name}', which has no section mapper here.",
                    nameof(document));
        }
    }

    private byte[] WriteDocument(NodeheimDocument document, IDocumentFormat format,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        List<TreeElement> sections = BuildSections(document, cancellationToken);

        using MemoryStream buffer = new();
        DocumentMapper.Write(format.CreateWriter(buffer), sections);
        return buffer.ToArray();
    }

    /// <summary>
    /// Builds the sections of a document: each model through its section mapper, then the kept sections unchanged.
    /// </summary>
    private List<TreeElement> BuildSections(NodeheimDocument document, CancellationToken cancellationToken)
    {
        const int maxChildLevels = TreeElement.MaxLevels - DocumentMapper.ContentLevel;

        List<TreeElement> sections = [];
        foreach ((SectionKey sectionKey, object model) in document.Models)
        {
            IRegisteredSectionMapper mapper = _mappersBySectionKey[sectionKey];
            cancellationToken.ThrowIfCancellationRequested();
            IEnumerable<TreeElement>? written = mapper.Write(model);
            if (written is null)
                throw new InvalidOperationException(
                    $"Section '{mapper.SectionKey.Name}': the mapper returned no children.");

            List<TreeElement> children = [];
            foreach (TreeElement? child in written)
            {
                if (child is null)
                    throw new InvalidOperationException(
                        $"Section '{mapper.SectionKey.Name}': the mapper returned a child that is null.");

                if (child.Levels > maxChildLevels)
                    throw new InvalidOperationException(
                        $"Section '{mapper.SectionKey.Name}': the mapper returned a child with more than "
                        + $"{maxChildLevels} levels.");

                children.Add(child);
            }

            sections.Add(DocumentMapper.CreateSection(mapper.SectionKey.Name, mapper.ContentVersion, children));
        }

        // Kept sections are written as read; a model of the same section name wins.
        HashSet<string> modelSectionNames = new(
            document.Models.Keys.Select(sectionKey => sectionKey.Name), StringComparer.Ordinal);
        foreach ((string sectionName, TreeElement kept) in document.KeptSections)
        {
            if (!modelSectionNames.Contains(sectionName))
            {
                sections.Add(kept);
            }
        }

        return sections;
    }
}
