namespace Nodeheim.Persistence.Documents;

/// <summary>
/// Defines the registration of one owner, to which the owner adds the section mappers of its sections.
/// </summary>
public interface IMapperRegistration
{
    /// <summary>
    /// Adds a section mapper of the owner.
    /// </summary>
    /// <remarks>
    /// The section mapper is collected, not yet registered. It is checked when the owner is added, together with
    /// the other section mappers of the owner: its section type must be a valid name, its owner part (the name up
    /// to the last dot) must equal the name of the owner, and it must be neither already registered nor added
    /// twice by the owner. If a check fails, the owner is rejected and none of its section mappers is registered.
    /// </remarks>
    /// <typeparam name="TModel">The type of the model.</typeparam>
    /// <param name="mapper">The section mapper to add.</param>
    /// <exception cref="ArgumentNullException"><paramref name="mapper"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The owner has already been added or rejected.</exception>
    void Add<TModel>(ISectionMapper<TModel> mapper)
        where TModel : class;
}
