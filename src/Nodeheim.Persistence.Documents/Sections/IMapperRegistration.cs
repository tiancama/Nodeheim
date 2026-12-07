namespace Nodeheim.Persistence.Documents;

/// <summary>
/// Defines the registration of one owner, to which the owner adds the section mappers of its sections.
/// </summary>
public interface IMapperRegistration
{
    /// <summary>
    /// Adds a section mapper of the owner.
    /// </summary>
    /// <typeparam name="TModel">The type of the model.</typeparam>
    /// <param name="mapper">The section mapper to add.</param>
    /// <exception cref="ArgumentNullException"><paramref name="mapper"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// The section type of <paramref name="mapper"/> is not a valid name, does not start with the name of the owner
    /// and a dot, or is already registered; or <typeparamref name="TModel"/> is already registered.
    /// </exception>
    void Add<TModel>(ISectionMapper<TModel> mapper)
        where TModel : class;
}
