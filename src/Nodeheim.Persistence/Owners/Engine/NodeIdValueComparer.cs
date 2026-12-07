using Nodeheim.Persistence.Documents;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents the comparer that orders node IDs ordinally by their value text in a document.
/// </summary>
internal sealed class NodeIdValueComparer : IComparer<Guid>
{
    private NodeIdValueComparer()
    {
    }

    public static NodeIdValueComparer Instance { get; } = new();

    public int Compare(Guid x, Guid y) =>
        StringComparer.Ordinal.Compare(TreeConvert.ToValue(x), TreeConvert.ToValue(y));
}
