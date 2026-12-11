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
    /// <remarks>
    /// <inheritdoc path="/remarks/node()" />
    /// Errors of the environment, such as I/O errors, are not yet reported as issues and cause exceptions.
    /// </remarks>
    public NodeheimDocument? Load(string location, IIssueCollector issues)
    {
        byte[]? bytes = _storage.Read(location, issues);
        if (bytes is null) return null;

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

            object? model = mapper.Read(section,
                new SectionIssues(mapper.SectionType, section.Content, issues));

            // Provisional until the memento keeps the sections of a mapper that fails.
            if (model is null)
                return null;

            loaded.Set(mapper.SectionType, model);
        }

        return loaded;
    }

    /// <inheritdoc />
    /// <remarks>
    /// <inheritdoc path="/remarks/node()" />
    /// Errors of the environment, such as I/O errors, are not yet reported as issues and cause exceptions.
    /// </remarks>
    public void Save(string location, NodeheimDocument document, IIssueCollector issues)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(issues);

        IDocumentFormat format = GetFormat(location);

        if (document.Models.Count == 0)
            throw new ArgumentException("The document holds no model to save.", nameof(document));

        foreach (SectionType sectionType in document.Models.Keys)
        {
            if (!_mappersBySectionType.ContainsKey(sectionType))
                throw new ArgumentException(
                    $"The document holds a model of section type '{sectionType.Name}', which has no section mapper here.",
                    nameof(document));
        }

        List<(string SectionType, ContentVersion ContentVersion, TreeElement Content)> sections = [];
        foreach ((SectionType sectionType, object model) in document.Models)
        {
            ISectionMapper mapper = _mappersBySectionType[sectionType];
            TreeElement content = mapper.Write(model);
            if (content is null || content.IsStandIn)
                throw new InvalidOperationException(
                    $"Section '{mapper.SectionType.Name}': the mapper returned no content or an unresolved repetition.");

            sections.Add((mapper.SectionType.Name, mapper.ContentVersion, content));
        }

        using MemoryStream buffer = new();
        DocumentMapper.Write(format.CreateWriter(buffer), sections);
        _storage.Write(location, buffer.ToArray(), issues);
    }

    private IDocumentFormat GetFormat(string location)
    {
        string extension = Path.GetExtension(location);

        return _formats.FirstOrDefault(format =>
                format.DefaultFileExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
            ?? throw new ArgumentException(
                $"No document format is registered for the file extension '{extension}'.", nameof(location));
    }
}
