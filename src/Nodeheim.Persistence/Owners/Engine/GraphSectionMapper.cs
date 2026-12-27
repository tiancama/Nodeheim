using Nodeheim.Domain;

namespace Nodeheim.Persistence;

// The section mapper of engine.graph, which maps the section to a Graph.
internal sealed class GraphSectionMapper : ISectionMapper<Graph>
{
    public SectionKey<Graph> SectionKey => EngineOwner.Graph;

    public ContentVersion? ContentVersion => new(0, 2);

    public Graph? Read(Section section, SectionIssues issues)
    {
        ArgumentNullException.ThrowIfNull(issues);

        if (section.ContentVersion != ContentVersion)
        {
            issues.Add(EngineIssues.UnsupportedContentVersion, "Unsupported content version.");
            return null;
        }

        return GraphMapper.Read(section.Content, issues);
    }

    public IEnumerable<TreeElement> Write(Graph model) => GraphMapper.Write(model);
}
