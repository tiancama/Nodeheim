namespace Nodeheim.Persistence;

/// <summary>
/// Represents a section key.
/// </summary>
/// <remarks>
/// An application uses the instance that the owner offers rather than creating its own.
/// Two instances are equal when their concrete types are equal and their names are ordinally equal.
/// </remarks>
public abstract class SectionKey
{
    private protected SectionKey(string name)
    {
        Name = name;
    }

    /// <summary>
    /// Gets the section name; it starts with the name of its owner and a dot.
    /// </summary>
    public string Name { get; }

    /// <inheritdoc/>
    public override bool Equals(object? obj) =>
        obj is SectionKey other
        && other.GetType() == GetType()
        && string.Equals(other.Name, Name, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override int GetHashCode() =>
        HashCode.Combine(GetType(), StringComparer.Ordinal.GetHashCode(Name));
}
