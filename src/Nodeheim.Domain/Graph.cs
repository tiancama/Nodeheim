namespace Nodeheim.Domain;

/// <summary>
/// Represents a space of <see cref="Node"/> objects that manages the connections between them.
/// </summary>
/// <remarks>
/// Connections are mutual and change only through a <see cref="Graph"/>.
/// </remarks>
public sealed class Graph
{
    private readonly HashSet<Node> _nodes = new();

    /// <summary>
    /// Gets the <see cref="Node"/> objects registered in this graph.
    /// </summary>
    public IReadOnlySet<Node> Nodes => _nodes;

    /// <summary>
    /// Registers a <see cref="Node"/> in this graph.
    /// </summary>
    /// <param name="node">The <see cref="Node"/> to register.</param>
    /// <remarks>
    /// Registering a node that is already registered has no effect.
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
    /// Removing a node that is not registered has no effect.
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
    /// Connects two registered <see cref="Node"/> objects as neighbors.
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
    /// Disconnects two registered <see cref="Node"/> objects.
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
    /// <paramref name="a"/> or <paramref name="b"/> is not registered in this graph.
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
