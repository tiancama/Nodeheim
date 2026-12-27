namespace Nodeheim.Domain;

/// <summary>
/// Represents a point in a <see cref="Graph"/> that holds its neighbors itself.
/// </summary>
/// <remarks>
/// Connections are mutual and change only through a <see cref="Graph"/>.
/// </remarks>
public sealed class Node
{
    private readonly HashSet<Node> _neighbors = new();

    /// <summary>
    /// Gets the <see cref="Node"/> objects connected to this one.
    /// </summary>
    /// <remarks>
    /// The order of the <see cref="Node"/> objects is not guaranteed.
    /// Whether the collection reflects later changes is not guaranteed.
    /// </remarks>
    public IReadOnlySet<Node> Neighbors => _neighbors;

    /// <summary>
    /// Gets or initializes the unique identity of this <see cref="Node"/>.
    /// </summary>
    /// <remarks>
    /// Unless initialized, a new identity is assigned on creation.
    /// </remarks>
    public Guid Id { get; init; } = Guid.NewGuid();

    // Adds a one-sided neighbor reference. Intended for use by Graph only.
    internal bool AddNeighbor(Node other) => _neighbors.Add(other);

    // Removes a one-sided neighbor reference. Intended for use by Graph only.
    internal bool RemoveNeighbor(Node other) => _neighbors.Remove(other);
}
