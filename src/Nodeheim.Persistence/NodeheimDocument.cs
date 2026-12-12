using System.Diagnostics.CodeAnalysis;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents a document as the application holds it between loading and saving.
/// </summary>
/// <remarks>
/// The models are live instances, at most one per registered section key: one read from the file, or one attached
/// with <see cref="Set{TModel}(SectionKey{TModel}, TModel)"/>. Changes are made to the models themselves and are
/// written when the document is saved. <see cref="Set{TModel}(SectionKey{TModel}, TModel)"/> attaches or replaces a
/// model; the document holds the given instance, not a copy, and writes it when saved.
/// </remarks>
public sealed class NodeheimDocument
{
    private readonly IReadOnlySet<SectionKey> _registeredSectionKeys;
    private readonly Dictionary<SectionKey, object> _models = new();

    internal NodeheimDocument(IReadOnlySet<SectionKey> registeredSectionKeys)
    {
        _registeredSectionKeys = registeredSectionKeys;
    }

    /// <summary>
    /// Gets the held models by their section key.
    /// </summary>
    internal IReadOnlyDictionary<SectionKey, object> Models => _models;

    /// <summary>
    /// Gets the model of the specified section key.
    /// </summary>
    /// <typeparam name="TModel">The type of the model.</typeparam>
    /// <param name="sectionKey">The section key whose model to get.</param>
    /// <returns>The model.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sectionKey"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="sectionKey"/> is not registered, or the document holds no model of it.
    /// </exception>
    public TModel Get<TModel>(SectionKey<TModel> sectionKey)
        where TModel : class
    {
        if (!TryGet(sectionKey, out TModel? model))
            throw new InvalidOperationException($"The document holds no model of section key '{sectionKey.Name}'.");

        return model;
    }

    /// <summary>
    /// Tries to get the model of the specified section key.
    /// </summary>
    /// <typeparam name="TModel">The type of the model.</typeparam>
    /// <param name="sectionKey">The section key whose model to get.</param>
    /// <param name="model">The model, if one is available; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if a model is available; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sectionKey"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="sectionKey"/> is not registered.
    /// </exception>
    public bool TryGet<TModel>(SectionKey<TModel> sectionKey, [NotNullWhen(true)] out TModel? model)
        where TModel : class
    {
        ArgumentNullException.ThrowIfNull(sectionKey);
        ThrowIfNotRegistered(sectionKey);

        model = _models.TryGetValue(sectionKey, out object? held) ? (TModel)held : null;
        return model is not null;
    }

    /// <summary>
    /// Replaces the model of the specified section key.
    /// </summary>
    /// <typeparam name="TModel">The type of the model.</typeparam>
    /// <param name="sectionKey">The section key whose model to replace.</param>
    /// <param name="model">The model that replaces the current one.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="sectionKey"/> or <paramref name="model"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="sectionKey"/> is not registered.
    /// </exception>
    public void Set<TModel>(SectionKey<TModel> sectionKey, TModel model)
        where TModel : class
    {
        ArgumentNullException.ThrowIfNull(sectionKey);
        ArgumentNullException.ThrowIfNull(model);
        ThrowIfNotRegistered(sectionKey);

        _models[sectionKey] = model;
    }

    internal void Set(SectionKey sectionKey, object model)
    {
        ArgumentNullException.ThrowIfNull(sectionKey);
        ArgumentNullException.ThrowIfNull(model);

        _models[sectionKey] = model;
    }

    private void ThrowIfNotRegistered(SectionKey sectionKey)
    {
        if (!_registeredSectionKeys.Contains(sectionKey))
            throw new InvalidOperationException($"The section key '{sectionKey.Name}' is not registered.");
    }
}
