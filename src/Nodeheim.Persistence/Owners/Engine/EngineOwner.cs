using Nodeheim.Domain;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents the owner <c>engine</c>, which registers the section mapper of <c>engine.graph</c>.
/// </summary>
public sealed class EngineOwner : ISectionOwner
{
    /// <summary>
    /// The name of the owner <c>engine</c>, as it stands in every document.
    /// </summary>
    public const string OwnerName = "engine";

    /// <summary>
    /// Gets the section key <c>engine.graph</c>, whose section is mapped to a <see cref="Domain.Graph"/>.
    /// </summary>
    public static SectionKey<Graph> Graph { get; } = new(OwnerName, "graph");

    /// <inheritdoc/>
    public string Name => OwnerName;

    /// <inheritdoc/>
    public void RegisterMappers(IMapperRegistration registration)
    {
        ArgumentNullException.ThrowIfNull(registration);

        registration.Add(new GraphSectionMapper());
    }
}
