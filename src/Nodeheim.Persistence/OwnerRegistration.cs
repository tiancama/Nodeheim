using Nodeheim.Persistence.Documents;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents the registration of one owner, which collects the section mappers of its sections.
/// </summary>
/// <remarks>
/// The collected section mappers are checked and taken over by <see cref="SectionMapperRegistry.Add"/>.
/// </remarks>
internal sealed class OwnerRegistration : IMapperRegistration
{
    private readonly List<ISectionMapper> _mappers = new();
    private bool _isClosed;

    /// <inheritdoc/>
    public void Add<TModel>(ISectionMapper<TModel> mapper)
        where TModel : class
    {
        ArgumentNullException.ThrowIfNull(mapper);
        if (_isClosed)
            throw new InvalidOperationException("The registration of the owner is closed.");

        _mappers.Add(new SectionMapperWrapper<TModel>(mapper));
    }

    /// <summary>
    /// Closes the registration and returns the collected section mappers, in the order they were added.
    /// </summary>
    internal IReadOnlyList<ISectionMapper> Close()
    {
        _isClosed = true;
        return _mappers;
    }
}
