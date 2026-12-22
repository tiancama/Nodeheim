namespace Nodeheim.Persistence;

/// <summary>
/// Defines a section mapper, which turns one section into a model and the model back into that section.
/// </summary>
/// <typeparam name="TModel">The C# type of the model.</typeparam>
/// <remarks>
/// A section mapper holds no state between calls; one registered instance serves every document.
/// </remarks>
public interface ISectionMapper<TModel>
    where TModel : class
{
    /// <summary>
    /// Gets the section key of the section that this section mapper maps.
    /// </summary>
    SectionKey<TModel> SectionKey { get; }

    /// <summary>
    /// Gets the content version that this section mapper writes, or <see langword="null"/> to write none.
    /// </summary>
    /// <remarks>
    /// With <see langword="null"/>, no content version is written, and the owner decides which content versions it
    /// accepts when reading.
    /// </remarks>
    ContentVersion? ContentVersion { get; }

    /// <summary>
    /// Reads the model from the section.
    /// </summary>
    /// <param name="section">The section of <see cref="SectionKey"/> found in the document.</param>
    /// <param name="issues">The receiver of the issues of the section.</param>
    /// <returns>
    /// The model, possibly partial; or <see langword="null"/> if the section is rejected.
    /// </returns>
    /// <remarks>
    /// The section mapper is called only for a section present in the document. It reports issues only through
    /// <paramref name="issues"/>. It returns a model only if it reported no rejection, and <see langword="null"/> only
    /// if it reported at least one rejection. Any other result causes an <see cref="InvalidOperationException"/> that gives the section name.
    /// The owner decides how <see cref="Section.ContentVersion"/> affects reading. By convention, the issue codes are
    /// those of its owner; this is not checked.
    /// </remarks>
    TModel? Read(Section section, SectionIssues issues);

    /// <summary>
    /// Writes the model as the content of its section.
    /// </summary>
    /// <param name="model">The model.</param>
    /// <returns>
    /// The children of the content; can be empty. Repetitions from
    /// <see cref="TreeElement.Leaves(string, IEnumerable{string})"/>,
    /// <see cref="TreeElement.Leaves{T}(string, IEnumerable{T}, Func{T, string})"/>, or
    /// <see cref="TreeElement.Branches"/> are allowed.
    /// </returns>
    /// <remarks>
    /// Called by <c>Save</c> and <c>ComputeStateId</c>. The same state of the model must give the same children, or
    /// the document always counts as changed. The engine places the children in the branch that <see cref="Read"/> receives as
    /// <see cref="Section.Content"/>, and writes <see cref="ContentVersion"/> beside them if it is not
    /// <see langword="null"/>. The order of children with the same name is not kept; an owner that needs an order
    /// writes it as data, for example a counter per item. 4 + <see cref="TreeElement.Levels"/>
    /// of each returned tree element must not exceed <see cref="TreeElement.MaxLevels"/>.
    /// </remarks>
    IEnumerable<TreeElement> Write(TModel model);
}
