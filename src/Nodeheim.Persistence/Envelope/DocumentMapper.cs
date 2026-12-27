using Nodeheim.Issues;
using Nodeheim.Persistence.Adapters;

namespace Nodeheim.Persistence;

/// <summary>
/// Provides the mapping between the root element of a document and its sections.
/// </summary>
internal static class DocumentMapper
{
    internal const string StateIdName = "stateId";
    internal const string FormatName = "nodeheimFormat";
    internal const string SectionsName = "sections";
    internal const string ContentVersionName = "contentVersion";
    internal const string ContentName = "content";

    /// <summary>
    /// The level on which the content of a section lies: below the root element, <c>sections</c>, and the section.
    /// </summary>
    internal const int ContentLevel = 4;

    private const string SupportedFormat = "0.2";

    /// <summary>
    /// Reads the sections of a document from the root element of the input.
    /// </summary>
    /// <param name="root">The root element of the input.</param>
    /// <param name="issues">
    /// The collector that receives the rejection if <paramref name="root"/> is not a valid document, or the
    /// discrepancy if the content does not match the state ID.
    /// </param>
    /// <returns>
    /// The tree element of each section by section name, compared ordinally, or <see langword="null"/> if
    /// <paramref name="root"/> is not a valid document.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="root"/> or <paramref name="issues"/> is <see langword="null"/>.
    /// </exception>
    /// <remarks>
    /// <para>
    /// Reading stops at the first document rejection, so <see langword="null"/> comes with exactly one rejection and
    /// no other issue in <paramref name="issues"/>: <see cref="FormatIssues.NotNodeheimDocument"/>,
    /// <see cref="EnvelopeIssues.UnsupportedFormatVersion"/>, or <see cref="EnvelopeIssues.InvalidStructure"/>.
    /// Returned sections come with at most one issue, <see cref="EnvelopeIssues.StateIdMismatch"/>, if the state ID
    /// computed after all structure checks differs from <c>stateId</c>. The inside of the sections is not checked; that is up to
    /// <see cref="ReadSection"/>.
    /// </para>
    /// <para>
    /// Format contract: The root element is named <c>nodeheim</c> and has exactly one child each named
    /// <c>nodeheimFormat</c>, <c>stateId</c>, and <c>sections</c>, and no other children. The text of
    /// <c>nodeheimFormat</c> is <c>0.2</c>; it is checked right after the name of the root element, because another
    /// format version may structure the document differently. <c>stateId</c> is a leaf with any text.
    /// <c>sections</c> has at least one child; the name of each child is its section name, and each section name
    /// occurs only once, checked before any section is read.
    /// </para>
    /// </remarks>
    public static IReadOnlyDictionary<string, TreeElement>? Read(TreeElement root, IIssueCollector issues)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(issues);

        if (root.Name != IDocumentParser.RootName)
            return Reject(issues, FormatIssues.NotNodeheimDocument,
                $"Not a Nodeheim document: the root element is not named '{IDocumentParser.RootName}'.", "");

        TreeElement? format = root.GetElement(FormatName);
        if (format is null)
            return Reject(issues, FormatIssues.NotNodeheimDocument,
                "Not a Nodeheim document: 'nodeheimFormat' is missing or occurs more than once.", "");

        string? formatText = root.GetValue(FormatName);
        if (formatText is null)
            return Reject(issues, EnvelopeIssues.InvalidStructure,
                "Invalid structure: 'nodeheimFormat' is not a text.", "/nodeheimFormat");

        if (formatText != SupportedFormat)
            return Reject(issues, EnvelopeIssues.UnsupportedFormatVersion,
                "Unsupported format version.", "/nodeheimFormat");

        string? stateId = root.GetValue(StateIdName);
        if (stateId is null)
            return Reject(issues, EnvelopeIssues.InvalidStructure,
                "Invalid structure: 'stateId' is missing, occurs more than once, or is not a text.", "/stateId");

        TreeElement? sectionsEntry = root.GetElement(SectionsName);
        if (sectionsEntry is null)
            return Reject(issues, EnvelopeIssues.InvalidStructure,
                "Invalid structure: 'sections' is missing or occurs more than once.", "/sections");

        foreach (TreeElement child in root.Children)
        {
            if (child.Name is not (FormatName or StateIdName or SectionsName))
                return Reject(issues, EnvelopeIssues.InvalidStructure,
                    $"Invalid structure: unexpected child '{child.Name}'.", $"/{child.Name}");
        }

        if (sectionsEntry.Children.Count == 0)
            return Reject(issues, EnvelopeIssues.InvalidStructure,
                "Invalid structure: 'sections' has no sections.", "/sections");

        Dictionary<string, TreeElement> sections = new(StringComparer.Ordinal);
        foreach (TreeElement sectionEntry in sectionsEntry.Children)
        {
            if (!sections.TryAdd(sectionEntry.Name, sectionEntry))
                return Reject(issues, EnvelopeIssues.InvalidStructure,
                    $"Invalid structure: section '{sectionEntry.Name}' occurs more than once.",
                    $"/sections/{sectionEntry.Name}");
        }

        if (DocumentStateId.Compute(root) != stateId)
        {
            issues.Add(new Issue(EnvelopeIssues.StateIdMismatch,
                "The content does not match the state ID of the document.", "/stateId"));
        }

        return sections;
    }

    /// <summary>
    /// Writes a document with the given sections.
    /// </summary>
    /// <param name="writer">The writer that receives the document.</param>
    /// <param name="sections">
    /// The tree elements of the sections, as built by <see cref="CreateSection"/>; at least one, each with a
    /// different section name.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="writer"/> or <paramref name="sections"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="sections"/> is empty, contains <see langword="null"/>, or contains a section name more than
    /// once.
    /// </exception>
    /// <remarks>
    /// Format contract: The document is written in the order of <see cref="CanonicalOrder"/>. The state ID is a hash
    /// of the document without the state ID. The document is built once as a tree without the state ID, whose hash
    /// yields the state ID; the tree with the state ID is then written to <paramref name="writer"/>.
    /// </remarks>
    public static void Write(IDocumentWriter writer, IReadOnlyList<TreeElement> sections)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(sections);

        if (sections.Count == 0)
            throw new ArgumentException("At least one section is required.", nameof(sections));

        TreeElement withoutStateId = BuildTreeWithoutStateId(sections);
        string stateId = DocumentStateId.Compute(withoutStateId);
        TreeElement root = CanonicalOrder.OrderDocument(TreeElement.Branch(IDocumentParser.RootName,
            [.. withoutStateId.Children, TreeElement.Leaf(StateIdName, stateId)]));

        WriteTree(new ValidatingDocumentWriter(writer), root);
    }

    /// <summary>
    /// Computes the state ID that <see cref="Write"/> writes for the given sections, also for no section.
    /// </summary>
    internal static string ComputeStateId(IReadOnlyList<TreeElement> sections)
    {
        ArgumentNullException.ThrowIfNull(sections);

        return DocumentStateId.Compute(BuildTreeWithoutStateId(sections));
    }

    /// <summary>
    /// Builds the tree element of a section, with <c>contentVersion</c> only if a content version is given.
    /// </summary>
    /// <param name="sectionName">The section name.</param>
    /// <param name="contentVersion">The content version, or <see langword="null"/> to write none.</param>
    /// <param name="children">The children of the content.</param>
    /// <returns>The tree element of the section.</returns>
    internal static TreeElement CreateSection(string sectionName, ContentVersion? contentVersion,
        IReadOnlyList<TreeElement> children)
    {
        TreeElement content = TreeElement.Branch(ContentName, children.ToArray());

        return contentVersion is { } version
            ? TreeElement.Branch(sectionName, TreeElement.Leaf(ContentVersionName, version.ToString()), content)
            : TreeElement.Branch(sectionName, content);
    }

    /// <summary>
    /// Reads a section from its tree element.
    /// </summary>
    /// <param name="sectionEntry">The tree element of the section, named with its section name.</param>
    /// <param name="issues">The collector that receives the issues of the section.</param>
    /// <returns>
    /// The section, or <see langword="null"/> if the section is rejected.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="sectionEntry"/> or <paramref name="issues"/> is <see langword="null"/>.
    /// </exception>
    /// <remarks>
    /// <para>
    /// <see langword="null"/> comes with exactly one <see cref="EnvelopeIssues.InvalidSectionStructure"/> and no other
    /// issue of the section. A returned section may come with <see cref="EnvelopeIssues.UnexpectedChild"/> and
    /// <see cref="EnvelopeIssues.InvalidContentVersion"/> discrepancies. Which content versions are accepted and the
    /// inside of the content are not checked; that is up to the owner.
    /// </para>
    /// <para>
    /// Format contract: <c>content</c> occurs exactly once, as a leaf or a branch; a leaf with text rejects the
    /// section, a leaf without text is passed on unchanged as empty content. <c>contentVersion</c> is optional; a
    /// missing one is passed on as <see langword="null"/> without an issue. One that occurs more than once, is a
    /// branch, or is not in the form <c>major.minor</c> is not passed to the owner and is reported once as
    /// <see cref="EnvelopeIssues.InvalidContentVersion"/>. Every other child of a section is not passed to the owner
    /// and is reported as <see cref="EnvelopeIssues.UnexpectedChild"/> once per occurrence.
    /// </para>
    /// </remarks>
    internal static Section? ReadSection(TreeElement sectionEntry, IIssueCollector issues)
    {
        ArgumentNullException.ThrowIfNull(sectionEntry);
        ArgumentNullException.ThrowIfNull(issues);

        string path = $"/sections/{sectionEntry.Name}";

        // Counted directly: GetElements is meant for branches, and content may be a leaf.
        TreeElement[] contents = sectionEntry.Children.Where(child => child.Name == ContentName).ToArray();

        // GetNames is null exactly for a leaf with text.
        if (contents.Length != 1 || contents[0].GetNames() is null)
        {
            issues.Add(new Issue(EnvelopeIssues.InvalidSectionStructure,
                $"Invalid section structure: 'content' in section '{sectionEntry.Name}' is missing, occurs more "
                + "than once, or has text.", path));
            return null;
        }

        ReportUnexpectedEntries(sectionEntry, path, issues);

        return new Section(ReadContentVersion(sectionEntry, path, issues), contents[0]);
    }

    /// <summary>
    /// Writes a tree as write calls, starting with the name of its root.
    /// </summary>
    /// <param name="writer">The writer that receives the calls.</param>
    /// <param name="root">The root of the tree.</param>
    /// <remarks>
    /// An element with children or repetitions becomes a group; any other element becomes its text.
    /// </remarks>
    internal static void WriteTree(IDocumentWriter writer, TreeElement root)
    {
        writer.Name(root.Name);
        WriteValue(writer, root);
    }

    /// <summary>
    /// Builds the root element of a document without <c>stateId</c>, after checking the sections.
    /// </summary>
    private static TreeElement BuildTreeWithoutStateId(IReadOnlyList<TreeElement> sections)
    {
        HashSet<string> sectionNames = new(StringComparer.Ordinal);
        foreach (TreeElement? section in sections)
        {
            if (section is null)
                throw new ArgumentException("A section is null.", nameof(sections));

            if (!sectionNames.Add(section.Name))
                throw new ArgumentException(
                    $"The section name '{section.Name}' occurs more than once.", nameof(sections));
        }

        return TreeElement.Branch(IDocumentParser.RootName,
            TreeElement.Leaf(FormatName, SupportedFormat),
            TreeElement.Branch(SectionsName, sections.ToArray()));
    }

    private static void WriteValue(IDocumentWriter writer, TreeElement element)
    {
        IReadOnlyList<string> repetitionNames = element.GetRepetitionNames();

        if (element.Children.Count == 0 && repetitionNames.Count == 0)
        {
            writer.Value(element.Value);
            return;
        }

        writer.BeginGroup();

        // A name that occurs more than once is a repetition even without a marker, as after reading XML.
        HashSet<string> seenNames = new(StringComparer.Ordinal);
        HashSet<string> repeatedNames = new(StringComparer.Ordinal);
        foreach (TreeElement child in element.Children)
        {
            if (!seenNames.Add(child.Name))
                repeatedNames.Add(child.Name);
        }

        // A repetition without items stands where its name falls among the names of the children.
        Queue<string> emptyRepetitions = new(repetitionNames
            .Where(name => !seenNames.Contains(name))
            .Order(Comparer<string>.Create(CanonicalOrder.CompareNames)));

        HashSet<string> writtenRepetitions = new(StringComparer.Ordinal);
        foreach (TreeElement child in element.Children)
        {
            while (emptyRepetitions.Count > 0
                && CanonicalOrder.CompareNames(emptyRepetitions.Peek(), child.Name) < 0)
            {
                WriteEmptyRepetition(writer, emptyRepetitions.Dequeue());
            }

            if (!element.IsRepetition(child.Name) && !repeatedNames.Contains(child.Name))
            {
                writer.Name(child.Name);
                WriteValue(writer, child);
                continue;
            }

            if (!writtenRepetitions.Add(child.Name))
                continue;

            writer.Name(child.Name);
            writer.BeginRepeated();
            foreach (TreeElement item in element.Children)
            {
                if (item.Name == child.Name)
                {
                    WriteValue(writer, item);
                }
            }

            writer.EndRepeated();
        }

        while (emptyRepetitions.Count > 0)
        {
            WriteEmptyRepetition(writer, emptyRepetitions.Dequeue());
        }

        writer.EndGroup();
    }

    private static void WriteEmptyRepetition(IDocumentWriter writer, string name)
    {
        writer.Name(name);
        writer.BeginRepeated();
        writer.EndRepeated();
    }

    /// <summary>
    /// Reads the content version of a section and reports one that is present but not usable.
    /// </summary>
    private static ContentVersion? ReadContentVersion(TreeElement sectionEntry, string path, IIssueCollector issues)
    {
        TreeElement[] versions = sectionEntry.Children.Where(child => child.Name == ContentVersionName).ToArray();
        if (versions.Length == 0)
            return null;

        if (versions.Length == 1
            && versions[0].Children.Count == 0
            && ContentVersion.TryParse(versions[0].Value, out ContentVersion parsed))
            return parsed;

        issues.Add(new Issue(EnvelopeIssues.InvalidContentVersion,
            $"Invalid content version in section '{sectionEntry.Name}': it occurs more than once, is a branch, or is "
            + "not in the form major.minor, and is not passed to the owner.", $"{path}/{ContentVersionName}"));
        return null;
    }

    private static void ReportUnexpectedEntries(TreeElement sectionEntry, string path, IIssueCollector issues)
    {
        Dictionary<string, int> counts = new(StringComparer.Ordinal);
        foreach (TreeElement child in sectionEntry.Children)
        {
            counts[child.Name] = counts.GetValueOrDefault(child.Name) + 1;
        }

        Dictionary<string, int> positions = new(StringComparer.Ordinal);
        foreach (TreeElement child in sectionEntry.Children)
        {
            if (child.Name is ContentVersionName or ContentName)
                continue;

            int position = positions.GetValueOrDefault(child.Name) + 1;
            positions[child.Name] = position;

            string childPath = counts[child.Name] > 1
                ? $"{path}/{child.Name}/{position}"
                : $"{path}/{child.Name}";

            issues.Add(new Issue(EnvelopeIssues.UnexpectedChild,
                $"Unexpected child '{child.Name}' in section '{sectionEntry.Name}' is not passed to the owner.",
                childPath));
        }
    }

    private static IReadOnlyDictionary<string, TreeElement>? Reject(IIssueCollector issues, IssueDefinition definition,
        string message, string path)
    {
        issues.Add(new Issue(definition, message, path));
        return null;
    }
}
