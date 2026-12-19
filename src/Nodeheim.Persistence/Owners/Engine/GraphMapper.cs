using Nodeheim.Domain;

namespace Nodeheim.Persistence;

internal static class GraphMapper
{
    private const string NodesName = "nodes";
    private const string ConnectionsName = "connections";
    private const string ConnectionName = "connection";
    private const string IdName = "id";

    /// <summary>
    /// Reads a graph from the content of a section.
    /// </summary>
    /// <param name="content">The content to read.</param>
    /// <param name="issues">The collector that receives the issues found while reading.</param>
    /// <returns>
    /// The graph, or <see langword="null"/> if the content is rejected; the rejection is added to
    /// <paramref name="issues"/>.
    /// </returns>
    internal static Graph? Read(TreeElement content, SectionIssues issues)
    {
        TreeElement? nodesEntry = content.GetElement(NodesName);

        if (nodesEntry is null)
            return Reject(issues, "Invalid structure: 'nodes' is missing or occurs more than once.", content);

        TreeElement? connectionsEntry = content.GetElement(ConnectionsName);
        if (connectionsEntry is null)
            return Reject(issues, "Invalid structure: 'connections' is missing or occurs more than once.", content);

        if (nodesEntry.GetElements(IdName) is null)
            return Reject(issues, "Invalid structure: 'nodes' is not a list of 'id' values.", nodesEntry);

        if (connectionsEntry.GetElements(ConnectionName) is null)
            return Reject(issues, "Invalid structure: 'connections' is not a list of 'connection' values.",
                connectionsEntry);

        // No rejection follows from here on; issues are reported in the order of the file.
        ReportUnexpectedEntries(content, issues, NodesName, ConnectionsName);

        Graph graph = new();
        Dictionary<Guid, Node> nodesById = new();

        int nodeIndex = 0;
        foreach (TreeElement child in nodesEntry.Children)
        {
            if (child.Name != IdName)
            {
                issues.Add(EngineIssues.UnexpectedChild, $"Unexpected child '{child.Name}' in 'nodes' is left out.",
                    child);
                continue;
            }

            int i = nodeIndex++;

            if (child.Children.Count > 0)
            {
                issues.Add(EngineIssues.InvalidItem, $"Invalid item: 'nodes' item {i} is not a value.", child);
                continue;
            }

            if (!TreeConvert.TryToGuid(child.Value, out Guid id))
            {
                issues.Add(EngineIssues.InvalidItem, $"Invalid item: 'nodes' item {i} is not a GUID.", child);
                continue;
            }

            Node node = new() { Id = id };
            if (!nodesById.TryAdd(id, node))
            {
                issues.Add(EngineIssues.InvalidItem, $"Invalid item: 'nodes' item {i} duplicates an earlier item.",
                    child);
                continue;
            }

            graph.AddNode(node);
        }

        int connectionIndex = 0;
        foreach (TreeElement connection in connectionsEntry.Children)
        {
            if (connection.Name != ConnectionName)
            {
                issues.Add(EngineIssues.UnexpectedChild,
                    $"Unexpected child '{connection.Name}' in 'connections' is left out.", connection);
                continue;
            }

            int i = connectionIndex++;
            IReadOnlyList<TreeElement>? pair = connection.GetElements(IdName);
            if (pair is null || pair.Count != 2 || pair.Any(id => id.Children.Count > 0))
            {
                issues.Add(EngineIssues.InvalidItem,
                    $"Invalid item: 'connections' item {i} does not consist of exactly two 'id' values.", connection);
                continue;
            }

            if (!TreeConvert.TryToGuid(pair[0].Value, out Guid idA))
            {
                issues.Add(EngineIssues.InvalidItem, $"Invalid item: 'connections' item {i} has an invalid ID.",
                    pair[0]);
                continue;
            }

            if (!TreeConvert.TryToGuid(pair[1].Value, out Guid idB))
            {
                issues.Add(EngineIssues.InvalidItem, $"Invalid item: 'connections' item {i} has an invalid ID.",
                    pair[1]);
                continue;
            }

            if (!nodesById.TryGetValue(idA, out Node? nodeA))
            {
                issues.Add(EngineIssues.InvalidItem,
                    $"Invalid item: 'connections' item {i} refers to a node that is not in 'nodes'.", pair[0]);
                continue;
            }

            if (!nodesById.TryGetValue(idB, out Node? nodeB))
            {
                issues.Add(EngineIssues.InvalidItem,
                    $"Invalid item: 'connections' item {i} refers to a node that is not in 'nodes'.", pair[1]);
                continue;
            }

            if (nodeA.Id == nodeB.Id)
            {
                issues.Add(EngineIssues.InvalidItem,
                    $"Invalid item: 'connections' item {i} connects a node to itself.", connection);
                continue;
            }

            if (!graph.Connect(nodeA, nodeB))
            {
                issues.Add(EngineIssues.InvalidItem,
                    $"Invalid item: 'connections' item {i} duplicates an earlier item.", connection);
                continue;
            }

            ReportUnexpectedEntries(connection, issues, IdName);
        }

        return graph;
    }

    /// <summary>
    /// Writes the children of the content of the <c>engine.graph</c> section.
    /// </summary>
    /// <param name="graph">The graph to write.</param>
    /// <returns>The children of the content: <c>nodes</c>, then <c>connections</c>.</returns>
    /// <remarks>
    /// Format contract: Node IDs are written in ascending order of their text. Each connection is written
    /// once, with the smaller ID first; connections are ordered by their first, then their second ID.
    /// </remarks>
    internal static IEnumerable<TreeElement> Write(Graph graph)
    {
        List<Guid> ids = [];
        List<(Guid A, Guid B)> connections = [];

        foreach (Node node in graph.Nodes)
        {
            ids.Add(node.Id);

            foreach (Node neighbor in node.Neighbors)
            {
                if (NodeIdValueComparer.Instance.Compare(node.Id, neighbor.Id) < 0)
                {
                    connections.Add((node.Id, neighbor.Id));
                }
            }
        }

        ids.Sort(NodeIdValueComparer.Instance);
        connections.Sort(CompareConnections);

        return
        [
            TreeElement.Branch(NodesName, TreeElement.Leaves(IdName, ids, TreeConvert.ToValue)),
            TreeElement.Branch(ConnectionsName,
                TreeElement.Branches(ConnectionName, connections,
                    c => [TreeElement.Leaves(IdName, [c.A, c.B], TreeConvert.ToValue)])),
        ];
    }

    private static int CompareConnections((Guid A, Guid B) x, (Guid A, Guid B) y)
    {
        int result = NodeIdValueComparer.Instance.Compare(x.A, y.A);
        return result != 0 ? result : NodeIdValueComparer.Instance.Compare(x.B, y.B);
    }

    private static void ReportUnexpectedEntries(TreeElement parent, SectionIssues issues,
        params string[] expectedNames)
    {
        foreach (TreeElement child in parent.Children)
        {
            if (!expectedNames.Contains(child.Name, StringComparer.Ordinal))
            {
                issues.Add(EngineIssues.UnexpectedChild,
                    $"Unexpected child '{child.Name}' in '{parent.Name}' is left out.", child);
            }
        }
    }

    private static Graph? Reject(SectionIssues issues, string message, TreeElement at)
    {
        issues.Add(EngineIssues.InvalidStructure, message, at);
        return null;
    }
}
