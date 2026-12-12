namespace Nodeheim.Persistence;

/// <summary>
/// Represents a section key whose section is mapped to a model of type <typeparamref name="TModel"/>.
/// </summary>
/// <typeparam name="TModel">The type of the model.</typeparam>
public sealed class SectionKey<TModel> : SectionKey
    where TModel : class
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SectionKey{TModel}"/> class.
    /// </summary>
    /// <param name="ownerName">The name of the owner.</param>
    /// <param name="localName">The local name: the part of the section name after the owner name and the dot.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="ownerName"/> is not a valid name, or <paramref name="localName"/> is not a valid name or
    /// contains a <c>.</c>.
    /// </exception>
    public SectionKey(string ownerName, string localName)
        : base(ownerName + "." + localName)
    {
        if (!TreeElement.IsValidName(ownerName))
            throw new ArgumentException("The owner name is not valid.", nameof(ownerName));

        if (!TreeElement.IsValidName(localName) || localName.Contains('.'))
            throw new ArgumentException("The local name is not valid or contains a dot.", nameof(localName));

        OwnerName = ownerName;
        LocalName = localName;
    }

    internal string OwnerName { get; }

    internal string LocalName { get; }
}
