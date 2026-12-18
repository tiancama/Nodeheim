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
    private readonly HashSet<Guid> _ids = new();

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
    /// The <see cref="Node.Id"/> of each <see cref="Node"/> must be unique within a <see cref="Graph"/>.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="node"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Another <see cref="Node"/> in the graph has the same <see cref="Node.Id"/> as <paramref name="node"/>.
    /// </exception>
    public void AddNode(Node node)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (ContainsSameObject(node)) return;
        if (_ids.Contains(node.Id))
            throw new ArgumentException("Another node in the graph has the same ID.", nameof(node));

        _nodes.Add(node);
        _ids.Add(node.Id);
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
        if (!ContainsSameObject(node)) return;

        foreach (Node n in node.Neighbors.ToList())
        {
            Disconnect(node, n);
        }

        _nodes.Remove(node);
        _ids.Remove(node.Id);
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

    private bool ContainsSameObject(Node node) =>
        _nodes.TryGetValue(node, out Node? existing) && ReferenceEquals(existing, node);
}
