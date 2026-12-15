namespace Nodeheim.Persistence;

/// <summary>
/// Defines the object to which one owner adds the section mappers of its sections.
/// </summary>
public interface IMapperRegistration
{
    /// <summary>
    /// Adds a section mapper of the owner.
    /// </summary>
    /// <remarks>
    /// The section mapper is not registered yet. It is checked together with the other section mappers of the owner
    /// once <see cref="ISectionOwner.RegisterMappers"/> returns; if a check fails, none of them is registered.
    /// </remarks>
    /// <typeparam name="TModel">The C# type of the model.</typeparam>
    /// <param name="mapper">The section mapper to add.</param>
    /// <exception cref="ArgumentNullException"><paramref name="mapper"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// <see cref="ISectionOwner.RegisterMappers"/> has already returned.
    /// </exception>
    void Add<TModel>(ISectionMapper<TModel> mapper)
        where TModel : class;
}
