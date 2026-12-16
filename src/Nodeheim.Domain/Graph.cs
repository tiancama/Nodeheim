namespace Nodeheim.Domain;

/// <summary>
/// Represents a space of <see cref="Node"/> objects that manages the connections between them.
/// </summary>
/// <remarks>
/// Connections are mutual and change only through a <see cref="Graph"/>.
/// The behaviour of a <see cref="Node"/> added to more than one <see cref="Graph"/> is not guaranteed.
/// </remarks>
public sealed class Graph
{
    private readonly HashSet<Node> _nodes = new();

    /// <summary>
    /// Gets the <see cref="Node"/> objects in the graph.
    /// </summary>
    /// <remarks>
    /// The order of the <see cref="Node"/> objects is not guaranteed.
    /// Whether the collection reflects later changes is not guaranteed.
    /// </remarks>
    public IReadOnlySet<Node> Nodes => _nodes;

    /// <summary>
    /// Adds a <see cref="Node"/> to the graph.
    /// </summary>
    /// <param name="node">The <see cref="Node"/> to add.</param>
    /// <remarks>
    /// Adding a node that is already in the graph has no effect.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="node"/> is <see langword="null"/>.</exception>
    public void AddNode(Node node)
    {
        ArgumentNullException.ThrowIfNull(node);
        _nodes.Add(node);
    }

    /// <summary>
    /// Removes a <see cref="Node"/> from this graph and disconnects it from all its neighbors.
    /// </summary>
    /// <param name="node">The <see cref="Node"/> to remove.</param>
    /// <remarks>
    /// Removing a node that is not in the graph has no effect.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="node"/> is <see langword="null"/>.</exception>
    public void RemoveNode(Node node)
    {
        ArgumentNullException.ThrowIfNull(node);

        foreach (Node n in node.Neighbors.ToList())
        {
            Disconnect(node, n);
        }

        _nodes.Remove(node);
    }

    /// <summary>
    /// Connects two <see cref="Node"/> objects in the graph as neighbors.
    /// </summary>
    /// <param name="a">The first <see cref="Node"/>.</param>
    /// <param name="b">The second <see cref="Node"/>.</param>
    /// <returns>
    /// <see langword="true"/> if the connection is new; otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="a"/> or <paramref name="b"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="a"/> or <paramref name="b"/> is not in the graph.
    /// </exception>
    public bool Connect(Node a, Node b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        if (!_nodes.Contains(a) || !_nodes.Contains(b))
            throw new ArgumentException("Only nodes in the graph can be connected");
        if (a.Equals(b)) return false;

        bool connected = a.AddNeighbor(b);
        b.AddNeighbor(a);
        return connected;
    }

    /// <summary>
    /// Disconnects two <see cref="Node"/> objects in the graph.
    /// </summary>
    /// <param name="a">The first <see cref="Node"/>.</param>
    /// <param name="b">The second <see cref="Node"/>.</param>
    /// <returns>
    /// <see langword="true"/> if the <see cref="Node"/> objects were connected; otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="a"/> or <paramref name="b"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="a"/> or <paramref name="b"/> is not in the graph.
    /// </exception>
    public bool Disconnect(Node a, Node b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        if (!_nodes.Contains(a) || !_nodes.Contains(b))
            throw new ArgumentException("Only nodes in the graph can be disconnected");

        bool disconnected = a.RemoveNeighbor(b);
        b.RemoveNeighbor(a);
        return disconnected;
    }
}
