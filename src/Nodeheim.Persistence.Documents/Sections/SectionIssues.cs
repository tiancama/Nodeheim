using System.Text;
using Nodeheim.Issues;

namespace Nodeheim.Persistence.Documents;

/// <summary>
/// Reports the issues of a section, each at the section or at an element of its content.
/// </summary>
public sealed class SectionIssues
{
    private readonly SectionType _sectionType;
    private readonly TreeElement? _content;
    private readonly IIssueCollector _issues;
    private bool _hasRejection;

    internal SectionIssues(SectionType sectionType, TreeElement? content, IIssueCollector issues)
    {
        ArgumentNullException.ThrowIfNull(sectionType);
        ArgumentNullException.ThrowIfNull(issues);

        _sectionType = sectionType;
        _content = content;
        _issues = issues;
    }

    /// <summary>
    /// Gets a value indicating whether an issue of kind <see cref="IssueKind.Rejection"/> was added.
    /// </summary>
    internal bool HasRejection => _hasRejection;

    /// <summary>
    /// Adds an issue at the section.
    /// </summary>
    /// <param name="definition">The definition that supplies the code and the kind.</param>
    /// <param name="message">A description of the issue for developers and logs.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="definition"/> or <paramref name="message"/> is <see langword="null"/>.
    /// </exception>
    public void Add(IssueDefinition definition, string message)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(message);

        Report(definition, message, SectionPath());
    }

    /// <summary>
    /// Adds an issue at an element of the content of the section.
    /// </summary>
    /// <param name="definition">The definition that supplies the code and the kind.</param>
    /// <param name="message">A description of the issue for developers and logs.</param>
    /// <param name="at">The affected element: the content of the section or an element within it.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="definition"/>, <paramref name="message"/>, or <paramref name="at"/> is
    /// <see langword="null"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The section has no content, or <paramref name="at"/> is not an element of its content.
    /// </exception>
    public void Add(IssueDefinition definition, string message, TreeElement at)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(at);

        StringBuilder path = new(SectionPath());
        path.Append("/content");

        if (_content is null || !TryAppendPath(path, _content, at))
            throw new InvalidOperationException(
                $"The element is not part of the content of section '{_sectionType.Name}'.");

        Report(definition, message, path.ToString());
    }

    private static bool TryAppendPath(StringBuilder path, TreeElement element, TreeElement target)
    {
        if (ReferenceEquals(element, target))
            return true;

        IReadOnlyList<TreeElement> children = element.Children;
        for (int i = 0; i < children.Count; i++)
        {
            TreeElement child = children[i];
            int length = path.Length;
            path.Append('/').Append(child.Name);

            int position = 0;
            int count = 0;
            for (int j = 0; j < children.Count; j++)
            {
                if (children[j].Name != child.Name)
                    continue;

                count++;
                if (j <= i)
                    position = count;
            }

            if (count > 1)
                path.Append('/').Append(position);

            if (TryAppendPath(path, child, target))
                return true;

            path.Length = length;
        }

        return false;
    }

    private string SectionPath() => $"/sections/{_sectionType.Name}";

    private void Report(IssueDefinition definition, string message, string path)
    {
        if (definition.Kind == IssueKind.Rejection)
            _hasRejection = true;

        _issues.Add(new Issue(definition, message, path));
    }
}
