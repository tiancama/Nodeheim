using Nodeheim.Issues;
using Nodeheim.Persistence.Adapters;

namespace Nodeheim.Persistence;

// The mapping between the root element of a document and its sections.
internal static class DocumentMapper
{
    internal const string StateIdName = "stateId";
    internal const string FormatName = "nodeheimFormat";
    internal const string SectionsName = "sections";
    internal const string ContentVersionName = "contentVersion";
    internal const string ContentName = "content";

    // The level on which the content of a section lies: below the root element, sections, and the section.
    internal const int ContentLevel = 4;

    private const string SupportedFormat = "0.2";

    // Reads the sections of a document from the root element of the input: the tree element of each section by
    // section name, compared ordinally, or null if root is not a valid document.
    //
    // Reading stops at the first document rejection, so null comes with exactly one rejection and no other issue in
    // issues: FormatIssues.NotNodeheimDocument, EnvelopeIssues.UnsupportedFormatVersion, or
    // EnvelopeIssues.InvalidStructure. Returned sections come with at most one issue, EnvelopeIssues.StateIdMismatch,
    // if the state ID computed after all structure checks differs from stateId. The inside of the sections is not
    // checked; that is up to ReadSection.
    //
    // Format contract: The root element is named nodeheim and has exactly one child each named nodeheimFormat,
    // stateId, and sections, and no other children. The text of nodeheimFormat is 0.2; it is checked right after the
    // name of the root element, because another format version may structure the document differently. stateId is a
    // leaf with any text. sections has at least one child; the name of each child is its section name, and each
    // section name occurs only once, checked before any section is read.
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

    // Writes a document with the given sections, as built by CreateSection. Throws ArgumentException if sections is
    // empty, contains null, or contains a section name more than once.
    //
    // Format contract: The document is written in the order of CanonicalOrder. The state ID is a hash of the document
    // without the state ID. The document is built once as a tree without the state ID, whose hash yields the state
    // ID; the tree with the state ID is then written to writer.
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

    // Computes the state ID that Write writes for the given sections, also for no section.
    internal static string ComputeStateId(IReadOnlyList<TreeElement> sections)
    {
        ArgumentNullException.ThrowIfNull(sections);

        return DocumentStateId.Compute(BuildTreeWithoutStateId(sections));
    }

    // Builds the tree element of a section, with contentVersion only if a content version is given; children are the
    // children of the content.
    internal static TreeElement CreateSection(string sectionName, ContentVersion? contentVersion,
        IReadOnlyList<TreeElement> children)
    {
        TreeElement content = TreeElement.Branch(ContentName, children.ToArray());

        return contentVersion is { } version
            ? TreeElement.Branch(sectionName, TreeElement.Leaf(ContentVersionName, version.ToString()), content)
            : TreeElement.Branch(sectionName, content);
    }

    // Reads a section from its tree element, named with its section name; null if the section is rejected.
    //
    // null comes with exactly one EnvelopeIssues.InvalidSectionStructure and no other issue of the section. A returned
    // section may come with EnvelopeIssues.UnexpectedChild and EnvelopeIssues.InvalidContentVersion discrepancies.
    // Which content versions are accepted and the inside of the content are not checked; that is up to the owner.
    //
    // Format contract: content occurs exactly once, as a leaf or a branch; a leaf with text rejects the section, a
    // leaf without text is passed on unchanged as empty content. contentVersion is optional; a missing one is passed
    // on as null without an issue. One that occurs more than once, is a branch, or is not in the form major.minor is
    // not passed to the owner and is reported once as EnvelopeIssues.InvalidContentVersion. Every other child of a
    // section is not passed to the owner and is reported as EnvelopeIssues.UnexpectedChild once per occurrence.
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

    // Writes a tree as write calls, starting with the name of its root. An element with children or repetitions
    // becomes a group; any other element becomes its text.
    internal static void WriteTree(IDocumentWriter writer, TreeElement root)
    {
        writer.Name(root.Name);
        WriteValue(writer, root);
    }

    // Builds the root element of a document without stateId, after checking the sections.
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

    // Reads the content version of a section and reports one that is present but not usable.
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
