using Nodeheim.Issues;

namespace Nodeheim.Persistence;

/// <summary>
/// Provides the definitions of the issues that concern the sections of the owner <c>engine</c>.
/// </summary>
internal static class EngineIssues
{
    /// <summary>
    /// Represents the rejection that the section <c>engine.graph</c> has an unsupported content version.
    /// </summary>
    internal static readonly IssueDefinition UnsupportedContentVersion =
        new(EngineOwner.Graph.Name, "unsupportedContentVersion", IssueKind.Rejection);

    /// <summary>
    /// Represents the rejection that the content of <c>engine.graph</c> does not have the expected structure.
    /// </summary>
    internal static readonly IssueDefinition InvalidStructure =
        new(EngineOwner.Graph.Name, "invalidStructure", IssueKind.Rejection);

    /// <summary>
    /// Represents the discrepancy that an item in <c>engine.graph</c> is invalid or duplicate and is skipped.
    /// </summary>
    internal static readonly IssueDefinition InvalidItem =
        new(EngineOwner.Graph.Name, "invalidItem", IssueKind.Discrepancy);

    /// <summary>
    /// Represents the discrepancy that the content of <c>engine.graph</c> contains a tree element that the format
    /// does not expect.
    /// </summary>
    /// <remarks>
    /// The tree element is left out; the rest of the section is still loaded.
    /// </remarks>
    internal static readonly IssueDefinition UnexpectedChild =
        new(EngineOwner.Graph.Name, "unexpectedChild", IssueKind.Discrepancy);
}
