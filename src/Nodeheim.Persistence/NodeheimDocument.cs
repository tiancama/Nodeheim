using System.Diagnostics.CodeAnalysis;
using Nodeheim.Persistence.Documents;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents a document as the application holds it between loading and saving.
/// </summary>
/// <remarks>
/// The models are live instances, at most one per registered section type: one read from the file, or one attached
/// with <see cref="Set{TModel}(SectionType{TModel}, TModel)"/>. Changes are made to the models themselves and are
/// written when the document is saved. <see cref="Set{TModel}(SectionType{TModel}, TModel)"/> attaches or replaces a
/// model; the document holds the given instance, not a copy, and writes it when saved.
/// </remarks>
public sealed class NodeheimDocument
{
    private readonly IReadOnlySet<SectionType> _registeredSectionTypes;
    private readonly Dictionary<SectionType, object> _models = new();

    internal NodeheimDocument(IReadOnlySet<SectionType> registeredSectionTypes)
    {
        _registeredSectionTypes = registeredSectionTypes;
    }

    /// <summary>
    /// Gets the held models by their section type.
    /// </summary>
    internal IReadOnlyDictionary<SectionType, object> Models => _models;

    /// <summary>
    /// Gets the model of the specified section type.
    /// </summary>
    /// <typeparam name="TModel">The type of the model.</typeparam>
    /// <param name="sectionType">The section type whose model to get.</param>
    /// <returns>The model.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sectionType"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="sectionType"/> is not registered, or the document holds no model of it.
    /// </exception>
    public TModel Get<TModel>(SectionType<TModel> sectionType)
        where TModel : class
    {
        if (!TryGet(sectionType, out TModel? model))
            throw new InvalidOperationException($"The document holds no model of section type '{sectionType.Name}'.");

        return model;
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
    /// <paramref name="sectionType"/> is not registered.
    /// </exception>
    public bool TryGet<TModel>(SectionType<TModel> sectionType, [NotNullWhen(true)] out TModel? model)
        where TModel : class
    {
        ArgumentNullException.ThrowIfNull(sectionType);
        ThrowIfNotRegistered(sectionType);

        model = _models.TryGetValue(sectionType, out object? held) ? (TModel)held : null;
        return model is not null;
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
    /// <paramref name="sectionType"/> is not registered.
    /// </exception>
    public void Set<TModel>(SectionType<TModel> sectionType, TModel model)
        where TModel : class
    {
        ArgumentNullException.ThrowIfNull(sectionType);
        ArgumentNullException.ThrowIfNull(model);
        ThrowIfNotRegistered(sectionType);

        _models[sectionType] = model;
    }

    internal void Set(SectionType sectionType, object model)
    {
        ArgumentNullException.ThrowIfNull(sectionType);
        ArgumentNullException.ThrowIfNull(model);

        _models[sectionType] = model;
    }

    private void ThrowIfNotRegistered(SectionType sectionType)
    {
        if (!_registeredSectionTypes.Contains(sectionType))
            throw new InvalidOperationException($"The section type '{sectionType.Name}' is not registered.");
    }
}
