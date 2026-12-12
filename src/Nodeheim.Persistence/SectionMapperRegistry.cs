namespace Nodeheim.Persistence;

/// <summary>
/// Represents the registration of the owners and their section mappers.
/// </summary>
/// <remarks>
/// An owner is checked together with all its section mappers and taken over only if every check passes, so that a
/// conflict surfaces at startup and a rejected owner leaves nothing behind. An owner name is a valid tree element
/// name and is registered at most once, with at least one section mapper. A section type belongs to at most one
/// section mapper, is a valid tree element name, and its owner part, the name up to its last dot, equals the name of
/// its owner.
/// </remarks>
internal sealed class SectionMapperRegistry
{
    private readonly List<IRegisteredSectionMapper> _mappers = new();
    private readonly HashSet<string> _ownerNames = new(StringComparer.Ordinal);
    private readonly HashSet<string> _sectionTypes = new(StringComparer.Ordinal);

    /// <summary>
    /// Gets the registered section mappers, in the order of registration, each as the wrapper created at
    /// registration rather than the registered instance itself.
    /// </summary>
    internal IReadOnlyList<IRegisteredSectionMapper> Mappers => _mappers;

    /// <summary>
    /// Registers an owner with its section mappers if all checks pass; otherwise registers nothing.
    /// </summary>
    /// <param name="owner">The name of the owner.</param>
    /// <param name="mappers">The section mappers of the owner, in the order they were added.</param>
    /// <exception cref="ArgumentNullException"><paramref name="owner"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="owner"/> is not a valid tree element name or is already registered;
    /// <paramref name="mappers"/> is empty; or a section type is not a valid tree element name, its owner part is not
    /// <paramref name="owner"/>, or it is already registered or occurs twice in <paramref name="mappers"/>.
    /// </exception>
    internal void Add(string owner, IReadOnlyList<IRegisteredSectionMapper> mappers)
    {
        ArgumentNullException.ThrowIfNull(owner);

        if (!TreeElement.IsValidName(owner) || _ownerNames.Contains(owner))
            throw new ArgumentException(
                $"Owner '{owner}': it is not a valid entry name or is already registered.", nameof(owner));

        if (mappers.Count == 0)
            throw new ArgumentException($"Owner '{owner}': it registers no section mapper.", nameof(owner));

        HashSet<string> sectionTypes = new(StringComparer.Ordinal);
        foreach (IRegisteredSectionMapper mapper in mappers)
        {
            string sectionType = mapper.SectionType.Name;

            if (!TreeElement.IsValidName(sectionType))
                throw Conflict(owner, sectionType, "it is not a valid entry name", nameof(mappers));

            if (!string.Equals(OwnerPart(sectionType), owner, StringComparison.Ordinal))
                throw Conflict(owner, sectionType, "its owner part is not the owner name", nameof(mappers));

            if (_sectionTypes.Contains(sectionType) || !sectionTypes.Add(sectionType))
                throw Conflict(owner, sectionType, "it is already registered", nameof(mappers));
        }

        _ownerNames.Add(owner);
        _sectionTypes.UnionWith(sectionTypes);
        _mappers.AddRange(mappers);
    }

    private static string? OwnerPart(string sectionType)
    {
        int lastDot = sectionType.LastIndexOf('.');
        return lastDot < 0 ? null : sectionType[..lastDot];
    }

    private static ArgumentException Conflict(string owner, string sectionType, string reason, string paramName) =>
        new($"Owner '{owner}', section type '{sectionType}': {reason}.", paramName);
}
