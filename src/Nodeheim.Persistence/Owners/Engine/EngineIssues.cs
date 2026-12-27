using Nodeheim.Issues;

namespace Nodeheim.Persistence;

// The definitions of the issues that concern the sections of the owner engine.
internal static class EngineIssues
{
    // The rejection that the section engine.graph has an unsupported content version.
    internal static readonly IssueDefinition UnsupportedContentVersion =
        new(EngineOwner.Graph.Name, "unsupportedContentVersion", IssueKind.Rejection);

    // The rejection that the content of engine.graph does not have the expected structure.
    internal static readonly IssueDefinition InvalidStructure =
        new(EngineOwner.Graph.Name, "invalidStructure", IssueKind.Rejection);

    // The discrepancy that an item in engine.graph is invalid or duplicate and is skipped.
    internal static readonly IssueDefinition InvalidItem =
        new(EngineOwner.Graph.Name, "invalidItem", IssueKind.Discrepancy);

    // The discrepancy that the content of engine.graph contains a tree element that the format does not expect. The
    // tree element is left out; the rest of the section is still loaded.
    internal static readonly IssueDefinition UnexpectedChild =
        new(EngineOwner.Graph.Name, "unexpectedChild", IssueKind.Discrepancy);
}
