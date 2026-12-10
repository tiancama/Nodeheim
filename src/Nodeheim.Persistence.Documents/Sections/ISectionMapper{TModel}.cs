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
    /// <param name="issues">The receiver of the issues of reading, each naming the affected element.</param>
    /// <returns>
    /// The model, possibly partial; an empty model if <paramref name="section"/> is <see langword="null"/>; or
    /// <see langword="null"/> if the section is rejected.
    /// </returns>
    /// <remarks>
    /// <para>
    /// If the section is missing, the mapper returns an empty model and reports nothing; creating new documents
    /// relies on this.
    /// </para>
    /// <para>
    /// The mapper reports issues only through <paramref name="issues"/>, with codes of the owner. It returns a
    /// model only if it reported no rejection, and <see langword="null"/> only if it reported at least one
    /// rejection. Any other result causes an <see cref="InvalidOperationException"/> that names the section type.
    /// </para>
    /// <para>
    /// <see cref="DocumentSection.Content"/> of <paramref name="section"/> may be <see langword="null"/>, as
    /// described there; the mapper then rejects the section. <see cref="DocumentSection.ContentVersion"/> may be
    /// <see langword="null"/> or any text; it is information for the owner, which decides how to read the content,
    /// for example by ignoring it or by reading each version differently.
    /// </para>
    /// </remarks>
    TModel? Read(DocumentSection? section, SectionIssues issues);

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
