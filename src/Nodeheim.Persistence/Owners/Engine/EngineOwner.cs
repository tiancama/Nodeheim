using Nodeheim.Domain;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents the engine as the owner of the section <c>engine.graph</c>.
/// </summary>
/// <remarks>
/// A graph under <see cref="Graph"/> is saved and loaded only if this owner is added with
/// <see cref="DocumentRepositoryBuilder.AddOwner"/>.
/// </remarks>
public sealed class EngineOwner : ISectionOwner
{
    /// <summary>
    /// Represents the name of the engine as an owner.
    /// </summary>
    public const string OwnerName = "engine";

    /// <summary>
    /// Gets the section key of <c>engine.graph</c>, whose model is a <see cref="Domain.Graph"/>.
    /// </summary>
    public static SectionKey<Graph> Graph { get; } = new(OwnerName, "graph");

    /// <inheritdoc/>
    public string Name => OwnerName;

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException"><paramref name="registration"/> is <see langword="null"/>.</exception>
    public void RegisterMappers(IMapperRegistration registration)
    {
        ArgumentNullException.ThrowIfNull(registration);

        registration.Add(new GraphSectionMapper());
    }
}
