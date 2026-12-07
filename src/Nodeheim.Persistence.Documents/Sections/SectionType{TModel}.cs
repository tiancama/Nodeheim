namespace Nodeheim.Persistence.Documents;

/// <summary>
/// Represents a section type whose section is mapped to a model of type <typeparamref name="TModel"/>.
/// </summary>
/// <typeparam name="TModel">The type of the model.</typeparam>
public sealed class SectionType<TModel> : SectionType
    where TModel : class
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SectionType{TModel}"/> class.
    /// </summary>
    /// <param name="ownerName">The name of the owner.</param>
    /// <param name="branchName">The name of the section within the owner.</param>
    public SectionType(string ownerName, string branchName)
        : base(ownerName + "." + branchName)
    {
        OwnerName = ownerName;
        BranchName = branchName;
    }

    internal string OwnerName { get; }

    internal string BranchName { get; }
}
