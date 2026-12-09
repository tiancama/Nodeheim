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
    /// <exception cref="ArgumentException">
    /// <paramref name="ownerName"/> is not a valid name, or <paramref name="branchName"/> is not a valid name or
    /// contains a <c>.</c>.
    /// </exception>
    public SectionType(string ownerName, string branchName)
        : base(ownerName + "." + branchName)
    {
        if (!TreeElement.IsValidName(ownerName))
            throw new ArgumentException("The owner name is not valid.", nameof(ownerName));

        if (!TreeElement.IsValidName(branchName) || branchName.Contains('.'))
            throw new ArgumentException("The branch name is not valid or contains a dot.", nameof(branchName));

        OwnerName = ownerName;
        BranchName = branchName;
    }

    internal string OwnerName { get; }

    internal string BranchName { get; }
}
