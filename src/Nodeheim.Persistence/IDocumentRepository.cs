using Nodeheim.Issues;
using Nodeheim.Persistence.Documents;
using Nodeheim.Persistence.Documents.Adapters;

namespace Nodeheim.Persistence;

/// <summary>
/// Defines the port through which the application loads and saves documents.
/// </summary>
public interface IDocumentRepository
{
    /// <summary>
    /// Gets the registered document formats, in the order of registration.
    /// </summary>
    /// <remarks>
    /// These are the objects that <see cref="Save(string, NodeheimDocument, IDocumentFormat)"/> accepts.
    /// </remarks>
    IReadOnlyList<IDocumentFormat> Formats { get; }

    /// <summary>
    /// Creates a new document that holds no model.
    /// </summary>
    /// <returns>The new document.</returns>
    /// <remarks>
    /// Models are attached with <see cref="NodeheimDocument.Set{TModel}(Documents.SectionType{TModel}, TModel)"/>.
    /// </remarks>
    NodeheimDocument Create();

    /// <summary>
    /// Loads the document at the specified location.
    /// </summary>
    /// <param name="location">The storage location of the document, such as a file path.</param>
    /// <param name="issues">The collector that receives the issues found while loading.</param>
    /// <returns>
    /// The loaded document, or <see langword="null"/> if the document or one of its sections is rejected.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// More than one registered document format recognizes the content of the file.
    /// </exception>
    /// <exception cref="StorageException">The storage fails to read the document.</exception>
    /// <remarks>
    /// The document format is recognized from the content of the file; the file extension of
    /// <paramref name="location"/> is ignored. If exactly one registered document format recognizes the content, its
    /// parser reads it; if none does, the result is <see langword="null"/> with a rejection; if more than one does,
    /// an exception is thrown. Sections
    /// of an unknown section type are skipped and reported as discrepancies. Each section of a registered section
    /// type that the document contains gives a model; a missing section gives none. <see langword="null"/> comes with a rejection
    /// in <paramref name="issues"/>; a document never does.
    /// </remarks>
    NodeheimDocument? Load(string location, IIssueCollector issues);

    /// <summary>
    /// Saves the document to the specified location.
    /// </summary>
    /// <param name="location">The storage location of the document, such as a file path.</param>
    /// <param name="document">The document to save.</param>
    /// <param name="format">
    /// The document format to write with; one of the objects in <see cref="Formats"/>.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="location"/>, <paramref name="document"/>, or <paramref name="format"/> is
    /// <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="format"/> is not one of the objects in <see cref="Formats"/>, even if it equals one of them;
    /// <paramref name="document"/> holds no model; or <paramref name="document"/> holds a model of a section type
    /// that has no section mapper in this repository. Nothing is written then.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// A section mapper returns no content or an unresolved repetition; nothing is written then.
    /// </exception>
    /// <exception cref="StorageException">The storage fails to write the document.</exception>
    /// <remarks>
    /// Each model that <paramref name="document"/> holds contributes its section; a section type whose model was
    /// neither read from the file nor attached with
    /// <see cref="NodeheimDocument.Set{TModel}(Documents.SectionType{TModel}, TModel)"/> is not saved. The document
    /// replaces the document stored there.
    /// </remarks>
    void Save(string location, NodeheimDocument document, IDocumentFormat format);
}
