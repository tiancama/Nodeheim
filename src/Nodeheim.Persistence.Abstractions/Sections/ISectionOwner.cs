namespace Nodeheim.Persistence;

/// <summary>
/// Defines an owner, which registers the section mappers of its sections.
/// </summary>
public interface ISectionOwner
{
    /// <summary>
    /// Gets the name of the owner; each of its section names starts with this name and a dot.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Registers the section mappers of the owner.
    /// </summary>
    /// <param name="registration">The registration to which the section mappers are added.</param>
    void RegisterMappers(IMapperRegistration registration);
}
