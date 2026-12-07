using Nodeheim.Issues;
using Nodeheim.Persistence.Documents;

namespace Nodeheim.Persistence;

/// <summary>
/// Defines a registered section mapper whose model type is known only at run time.
/// </summary>
/// <remarks>
/// Instances are created by <see cref="SectionMapperRegistry"/> around an <see cref="ISectionMapper{TModel}"/>.
/// </remarks>
internal interface ISectionMapper
{
    /// <inheritdoc cref="ISectionMapper{TModel}.SectionType" />
    SectionType SectionType { get; }

    /// <inheritdoc cref="ISectionMapper{TModel}.ContentVersion" />
    ContentVersion ContentVersion { get; }

    /// <summary>
    /// Gets the type of the model.
    /// </summary>
    Type ModelType { get; }

    /// <inheritdoc cref="ISectionMapper{TModel}.Read" />
    object? Read(DocumentSection? section, IIssueCollector issues);

    /// <inheritdoc cref="ISectionMapper{TModel}.Write" />
    /// <exception cref="ArgumentException"><paramref name="model"/> is not of <see cref="ModelType"/>.</exception>
    TreeElement Write(object model);
}
