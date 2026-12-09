using Nodeheim.Persistence.Documents;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents the registration of one owner, to which its sections are added.
/// </summary>
/// <remarks>
/// Instances are created by <see cref="SectionMapperRegistry.Register(string)"/>.
/// </remarks>
internal sealed class OwnerRegistration : IMapperRegistration
{
    private readonly SectionMapperRegistry _registry;
    private readonly string _owner;

    internal OwnerRegistration(SectionMapperRegistry registry, string owner)
    {
        _registry = registry;
        _owner = owner;
    }

    /// <inheritdoc/>
    public void Add<TModel>(ISectionMapper<TModel> mapper)
        where TModel : class =>
        _registry.Add(_owner, mapper);
}
