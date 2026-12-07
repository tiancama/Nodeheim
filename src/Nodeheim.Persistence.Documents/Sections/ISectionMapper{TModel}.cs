using Nodeheim.Issues;

namespace Nodeheim.Persistence.Documents;

/// <summary>
/// Defines a section mapper, which maps one section to a model and the model back to that section.
/// </summary>
/// <typeparam name="TModel">The type of the model.</typeparam>
/// <remarks>
/// A section mapper holds no state between calls; one registered instance serves every document. A new section
/// requires a new section mapper.
/// </remarks>
public interface ISectionMapper<TModel>
    where TModel : class
{
    /// <summary>
    /// Gets the section type that this mapper maps.
    /// </summary>
    SectionType<TModel> SectionType { get; }

    /// <summary>
    /// Gets the content version that this mapper writes.
    /// </summary>
    ContentVersion ContentVersion { get; }

    /// <summary>
    /// Reads the model from the section.
    /// </summary>
    /// <param name="section">
    /// The section of <see cref="SectionType"/> found in the document, or <see langword="null"/> if the document
    /// does not contain it.
    /// </param>
    /// <param name="issues">The collector that receives the issues of reading.</param>
    /// <returns>
    /// The model; an empty model if <paramref name="section"/> is <see langword="null"/>; or
    /// <see langword="null"/> if the section cannot be read.
    /// </returns>
    /// <remarks>
    /// <see langword="null"/> means only that reading failed; the reason is reported to <paramref name="issues"/>
    /// with a code of the owner.
    /// If the section is missing, the mapper always returns an empty model and reports nothing; creating new
    /// documents relies on this.
    /// </remarks>
    TModel? Read(DocumentSection? section, IIssueCollector issues);

    /// <summary>
    /// Writes the model as the content of its section.
    /// </summary>
    /// <param name="model">The model.</param>
    /// <returns>
    /// The content of the section; its name is replaced when the content is placed in the document.
    /// </returns>
    /// <remarks>
    /// Called once per save; the content is written in <see cref="ContentVersion"/>.
    /// </remarks>
    TreeElement Write(TModel model);
}
