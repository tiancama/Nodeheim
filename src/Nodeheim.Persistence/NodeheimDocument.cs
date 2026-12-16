using System.Diagnostics.CodeAnalysis;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents a document as an application sees it, loaded or new.
/// </summary>
/// <remarks>
/// The document holds at most one model per registered section key, read on load or attached with
/// <see cref="Set{TModel}(SectionKey{TModel}, TModel)"/>. It holds the instance itself, not a copy, so changes to a
/// model are saved with the document.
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
    /// <typeparam name="TModel">The C# type of the model.</typeparam>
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
    /// <typeparam name="TModel">The C# type of the model.</typeparam>
    /// <param name="sectionKey">The section key whose model to get.</param>
    /// <param name="model">
    /// When this method returns, contains the model if the document holds one; otherwise, <see langword="null"/>.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the document holds a model of <paramref name="sectionKey"/>; otherwise,
    /// <see langword="false"/>.
    /// </returns>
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
    /// Attaches or replaces the model of the specified section key.
    /// </summary>
    /// <typeparam name="TModel">The C# type of the model.</typeparam>
    /// <param name="sectionKey">The section key whose model to attach or replace.</param>
    /// <param name="model">The model to attach; it replaces any current one.</param>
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
