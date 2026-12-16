namespace Nodeheim.Persistence;

/// <summary>
/// Represents the registration of one owner, which collects the section mappers of its sections.
/// </summary>
/// <remarks>
/// The collected section mappers are checked and taken over by <see cref="SectionMapperRegistry.Add"/>.
/// </remarks>
internal sealed class OwnerRegistration : IMapperRegistration
{
    private readonly List<IRegisteredSectionMapper> _mappers = new();
    private bool _isClosed;

    /// <summary>
    /// Gets whether a <see langword="null"/> section mapper was passed to <see cref="Add"/>, even if the owner caught
    /// the exception.
    /// </summary>
    internal bool ReceivedNullMapper { get; private set; }

    /// <inheritdoc/>
    public void Add<TModel>(ISectionMapper<TModel> mapper)
        where TModel : class
    {
        if (mapper is null)
        {
            ReceivedNullMapper = true;
            throw new ArgumentNullException(nameof(mapper));
        }

        if (_isClosed)
            throw new InvalidOperationException("The registration of the owner is closed.");

        _mappers.Add(new RegisteredSectionMapper<TModel>(mapper));
    }

    /// <summary>
    /// Closes the registration and returns the collected section mappers, in the order they were added.
    /// </summary>
    internal IReadOnlyList<IRegisteredSectionMapper> Close()
    {
        _isClosed = true;
        return _mappers;
    }
}
