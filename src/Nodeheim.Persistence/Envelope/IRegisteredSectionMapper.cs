namespace Nodeheim.Persistence;

/// <summary>
/// Defines a registered section mapper whose model type is known only at run time.
/// </summary>
/// <remarks>
/// Instances are created by <see cref="SectionMapperRegistry"/> around an <see cref="ISectionMapper{TModel}"/>.
/// </remarks>
internal interface IRegisteredSectionMapper
{
    /// <inheritdoc cref="ISectionMapper{TModel}.SectionKey" />
    SectionKey SectionKey { get; }

    /// <inheritdoc cref="ISectionMapper{TModel}.ContentVersion" />
    ContentVersion ContentVersion { get; }

    /// <inheritdoc cref="ISectionMapper{TModel}.Read" />
    /// <exception cref="InvalidOperationException">
    /// The mapper returned a model after a rejection or for a section without content, or <see langword="null"/>
    /// without a rejection.
    /// </exception>
    object? Read(Section section, SectionIssues issues);

    /// <inheritdoc cref="ISectionMapper{TModel}.Write" />
    /// <exception cref="ArgumentException"><paramref name="model"/> is not of the model type of the mapper.</exception>
    IEnumerable<TreeElement> Write(object model);
}
