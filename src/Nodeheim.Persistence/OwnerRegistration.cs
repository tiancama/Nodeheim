namespace Nodeheim.Persistence;

// The registration of one owner, which collects the section mappers of its sections. The collected section mappers are
// checked and taken over by SectionMapperRegistry.Add.
internal sealed class OwnerRegistration : IMapperRegistration
{
    private readonly List<IRegisteredSectionMapper> _mappers = new();
    private bool _isClosed;

    // Whether a null section mapper was passed to Add, even if the owner caught the exception.
    internal bool ReceivedNullMapper { get; private set; }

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

    // Closes the registration and returns the collected section mappers, in the order they were added.
    internal IReadOnlyList<IRegisteredSectionMapper> Close()
    {
        _isClosed = true;
        return _mappers;
    }
}
