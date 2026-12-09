using System.Diagnostics.CodeAnalysis;
using Nodeheim.Persistence.Documents;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents a document as the application holds it between loading and saving.
/// </summary>
/// <remarks>
/// The models are live instances, one per registered section type. Changes are made to the models themselves and
/// are written when the document is saved. A model can be replaced with
/// <see cref="Set{TModel}(SectionType{TModel}, TModel)"/>; the document holds the given instance, not a copy, and
/// writes it when saved.
/// </remarks>
public sealed class NodeheimDocument
{
    private readonly Dictionary<SectionType, object> _models = new();

    internal NodeheimDocument()
    {
    }

    /// <summary>
    /// Gets the model of the specified section type.
    /// </summary>
    /// <typeparam name="TModel">The type of the model.</typeparam>
    /// <param name="sectionType">The section type whose model to get.</param>
    /// <returns>The model.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sectionType"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="sectionType"/> is not in the document.
    /// </exception>
    public TModel Get<TModel>(SectionType<TModel> sectionType)
        where TModel : class
    {
        ArgumentNullException.ThrowIfNull(sectionType);

        if (!_models.TryGetValue(sectionType, out object? model))
            throw new InvalidOperationException($"The section type '{sectionType.Name}' is not in the document.");

        return (TModel)model;
    }

    /// <summary>
    /// Tries to get the model of the specified section type.
    /// </summary>
    /// <typeparam name="TModel">The type of the model.</typeparam>
    /// <param name="sectionType">The section type whose model to get.</param>
    /// <param name="model">The model, if one is available; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if a model is available; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sectionType"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="sectionType"/> is not in the document.
    /// </exception>
    public bool TryGet<TModel>(SectionType<TModel> sectionType, [NotNullWhen(true)] out TModel? model)
        where TModel : class
    {
        model = Get(sectionType);
        return true;
    }

    /// <summary>
    /// Replaces the model of the specified section type.
    /// </summary>
    /// <typeparam name="TModel">The type of the model.</typeparam>
    /// <param name="sectionType">The section type whose model to replace.</param>
    /// <param name="model">The model that replaces the current one.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="sectionType"/> or <paramref name="model"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="sectionType"/> is not in the document.
    /// </exception>
    public void Set<TModel>(SectionType<TModel> sectionType, TModel model)
        where TModel : class
    {
        ArgumentNullException.ThrowIfNull(sectionType);
        ArgumentNullException.ThrowIfNull(model);

        if (!_models.ContainsKey(sectionType))
            throw new InvalidOperationException($"The section type '{sectionType.Name}' is not in the document.");

        _models[sectionType] = model;
    }

    internal object Get(SectionType sectionType) => _models[sectionType];

    internal void Set(SectionType sectionType, object model)
    {
        ArgumentNullException.ThrowIfNull(sectionType);
        ArgumentNullException.ThrowIfNull(model);

        _models[sectionType] = model;
    }
}
