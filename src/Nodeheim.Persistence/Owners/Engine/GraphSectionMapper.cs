using Nodeheim.Domain;
using Nodeheim.Persistence.Documents;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents the section mapper of <c>engine.graph</c>, which maps the section to a <see cref="Graph"/>.
/// </summary>
/// <remarks>
/// Format contract: The content version of <c>engine.graph</c> is <c>0.2</c>; another version rejects the section
/// with <c>engine.graph.unsupportedContentVersion</c>. Without <c>engine.graph</c>, the model is an empty graph.
/// </remarks>
internal sealed class GraphSectionMapper : ISectionMapper<Graph>
{
    public SectionType<Graph> SectionType => EngineOwner.Graph;

    public ContentVersion ContentVersion => new(0, 2);

    public Graph? Read(DocumentSection? section, SectionIssues issues)
    {
        ArgumentNullException.ThrowIfNull(issues);

        if (section is null)
            return new Graph();

        if (!ContentVersion.TryParse(section.ContentVersion, out ContentVersion version) || version != ContentVersion)
        {
            issues.Add(EngineIssues.UnsupportedContentVersion, "Unsupported content version.");
            return null;
        }

        if (section.Content is null)
        {
            issues.Add(EngineIssues.InvalidStructure,
                "Invalid structure: 'content' is missing or occurs more than once.");
            return null;
        }

        return GraphMapper.Read(section.Content, issues);
    }

    public TreeElement Write(Graph model) => GraphMapper.Write(model);
}
