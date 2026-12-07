namespace Nodeheim.Persistence.Documents;

/// <summary>
/// Represents a section type.
/// </summary>
/// <remarks>
/// An application uses the instance that the owner offers rather than creating its own.
/// Two instances are equal when their concrete types are equal and their names are ordinally equal.
/// </remarks>
public abstract class SectionType
{
    private protected SectionType(string name)
    {
        Name = name;
    }

    /// <summary>
    /// Gets the name of the section type; it starts with the name of its owner and a dot.
    /// </summary>
    public string Name { get; }

    /// <inheritdoc/>
    public override bool Equals(object? obj) =>
        obj is SectionType other
        && other.GetType() == GetType()
        && string.Equals(other.Name, Name, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override int GetHashCode() =>
        HashCode.Combine(GetType(), StringComparer.Ordinal.GetHashCode(Name));
}
